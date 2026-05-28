# 🎓 School Portal — Students & Grades Microservices

A learning-oriented microservices project built with **.NET 9**, **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**, orchestrated via **Docker Compose**.

---

## Table of Contents

- [Architecture Overview](#architecture-overview)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Containers & Communication](#containers--communication)
- [Database Schema](#database-schema)
- [How to Run](#how-to-run)
- [API Reference](#api-reference)
- [Environment Configuration](#environment-configuration)

---

## Architecture Overview

```
┌──────────────────────────────────────────────────────────────────┐
│                      Docker Compose Network                       │
│                     "student-network" (bridge)                    │
│                                                                   │
│  ┌───────────────────────┐        ┌───────────────────────┐       │
│  │                        │        │                        │       │
│  │   students-mvc         │        │   grades-mvc           │       │
│  │   (ASP.NET Core 9)     │◄──────►│   (ASP.NET Core 9)     │       │
│  │   Port 5001 → 8080     │  HTTP  │   Port 5002 → 8080     │       │
│  │   ┌────────────────┐   │        │   ┌────────────────┐   │       │
│  │   │ REST API        │   │        │   │ HTTP Client    │   │       │
│  │   │ /api/students   │──┼────────┼──►│ StudentService  │   │       │
│  │   └────────────────┘   │        │   └────────────────┘   │       │
│  │           │             │        │           │             │       │
│  └───────────┼─────────────┘        └───────────┼─────────────┘       │
│              │                                   │                   │
│              ▼                                   ▼                   │
│  ┌───────────────────────────────────────────────────────────────┐  │
│  │                          sqlserver                             │  │
│  │        mcr.microsoft.com/mssql/server:2022-latest              │  │
│  │                         Port 1433                              │  │
│  │  ┌─────────────────────────┐  ┌─────────────────────────┐      │  │
│  │  │  DockerStudentPortalDb  │  │   DockerGradePortalDb    │      │  │
│  │  │   Table: Students       │  │   Table: Grades          │      │  │
│  │  └─────────────────────────┘  └─────────────────────────┘      │  │
│  └───────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────┘
```

### Design Decisions

| Decision | Rationale |
|---|---|
| Separate databases | Each microservice owns its data — no shared database, enforcing bounded context |
| HTTP (REST) communication | Grades service fetches student names via HTTP calls to the Students REST API |
| Swagger on Students service | Exposes `/swagger` for interactive API exploration of all REST endpoints |
| Retry on SQL Server startup | Students DbContext uses `EnableRetryOnFailure(10, 30s)` to handle container startup race conditions |
| Logical foreign key | `Grade.StudentId` references the Students service by convention — no DB-level FK constraint, preserving service independence |

---

## Technology Stack

| Layer | Technology |
|---|---|
| Language | C# 13 (.NET 9) |
| Web Framework | ASP.NET Core MVC (Controllers + Razor Views) |
| ORM | Entity Framework Core 9 |
| Database | Microsoft SQL Server 2022 |
| API Documentation | Swashbuckle (Swagger UI at `/swagger`) |
| Containerization | Docker + Docker Compose |
| Base Images | `mcr.microsoft.com/dotnet/sdk:9.0` (build), `mcr.microsoft.com/dotnet/aspnet:9.0` (runtime) |
| Frontend | Razor `.cshtml` + Bootstrap 5 + Font Awesome 6 |
| HTTP Client | `IHttpClientFactory` with typed `HttpClient` (`IStudentService`) |

---

## Project Structure

```
SchoolPortal/
│
├── docker-compose.yml                        # Docker Compose orchestration (3 services)
├── .dockerignore                             # Docker build ignore rules
├── SchoolPortal.slnx                         # Visual Studio solution file
├── README.md                                 # This file
│
├── SchoolPortal.Students\                    # ── MICROSERVICE 1: Student Management
│   ├── Program.cs                            # App entry point, DI, Swagger, EF retry logic
│   ├── Dockerfile                            # Multi-stage Docker build
│   ├── SchoolPortal.Students.csproj
│   ├── appsettings.json                      # Local dev config (SQL Server)
│   ├── appsettings.Docker.json               # Docker runtime config
│   ├── appsettings.Development.json
│   │
│   ├── Controllers\
│   │   ├── HomeController.cs                 # Home page and error handling
│   │   ├── StudentsController.cs             # MVC CRUD for students (Razor views)
│   │   └── Api\
│   │       └── StudentsApiController.cs      # REST API: GET / POST / PUT / DELETE
│   │
│   ├── Models\
│   │   └── Student.cs                        # Student entity
│   │
│   ├── DTOs\
│   │   └── StudentDto.cs                     # API request/response records
│   │
│   ├── Configurations\
│   │   └── StudentConfiguration.cs           # EF Core Fluent API configuration
│   │
│   ├── Data\
│   │   └── StudentsDbContext.cs              # EF Core DbContext
│   │
│   ├── Migrations\                           # EF Core auto-generated migrations
│   │
│   ├── Views\
│   │   ├── Home\
│   │   │   ├── Index.cshtml                  # Dashboard view
│   │   │   └── Privacy.cshtml
│   │   ├── Students\
│   │   │   ├── Index.cshtml
│   │   │   ├── Details.cshtml
│   │   │   ├── Create.cshtml
│   │   │   ├── Edit.cshtml
│   │   │   └── Delete.cshtml
│   │   ├── Shared\
│   │   │   ├── _Layout.cshtml
│   │   │   ├── _ValidationScriptsPartial.cshtml
│   │   │   └── Error.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   │
│   └── wwwroot\                              # Static assets (CSS, JS, Bootstrap, jQuery)
│
└── SchoolPortal.Grades\                      # ── MICROSERVICE 2: Grade Management
    ├── Program.cs                            # App entry point, DI, typed HttpClient setup
    ├── Dockerfile                            # Multi-stage Docker build
    ├── SchoolPortal.Grades.csproj
    ├── appsettings.json                      # Local dev config
    ├── appsettings.Docker.json               # Docker runtime config
    ├── appsettings.Development.json
    │
    ├── Controllers\
    │   ├── HomeController.cs                 # Home page and error handling
    │   └── GradesController.cs               # MVC CRUD for grades (Razor views)
    │
    ├── Models\
    │   ├── Grade.cs                          # Grade entity
    │   └── ErrorViewModel.cs
    │
    ├── DTOs\
    │   └── StudentDto.cs                     # DTO for deserializing Students API responses
    │
    ├── ViewModels\
    │   ├── GradeIndexViewModel.cs
    │   ├── GradeFormViewModel.cs
    │   └── GradeDetailViewModel.cs
    │
    ├── Configurations\
    │   └── GradeConfiguration.cs             # EF Core Fluent API configuration
    │
    ├── Data\
    │   └── GradesDbContext.cs                # EF Core DbContext
    │
    ├── Services\
    │   ├── IStudentService.cs                # Interface for Students API client
    │   └── StudentService.cs                 # Typed HttpClient implementation
    │
    ├── Migrations\                           # EF Core auto-generated migrations
    │
    ├── Views\
    │   ├── Home\
    │   │   ├── Index.cshtml
    │   │   └── Privacy.cshtml
    │   ├── Grades\
    │   │   ├── Index.cshtml
    │   │   ├── Details.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   └── Delete.cshtml
    │   ├── Shared\
    │   │   ├── _Layout.cshtml
    │   │   ├── _ValidationScriptsPartial.cshtml
    │   │   └── Error.cshtml
    │   ├── _ViewImports.cshtml
    │   └── _ViewStart.cshtml
    │
    └── wwwroot\                              # Static assets (CSS, JS, Bootstrap, jQuery)
```

---

## Containers & Communication

### Container 1: `sqlserver`

| Property | Value |
|---|---|
| Image | `mcr.microsoft.com/mssql/server:2022-latest` |
| Port | `1433:1433` |
| Databases | `DockerStudentPortalDb`, `DockerGradePortalDb` |
| SA Password | Set via `SA_PASSWORD` env variable |
| Volume | `sqlserver-data` persisted to `/var/opt/mssql` |

### Container 2: `students-mvc`

| Property | Value |
|---|---|
| Exposed Port | `5001:8080` |
| Database | `DockerStudentPortalDb` |
| Responsibilities | MVC UI for student CRUD + REST API consumed by the Grades service |
| Depends On | `sqlserver` |
| Internal API Base | `http://students-mvc:8080` (Docker internal DNS) |

### Container 3: `grades-mvc`

| Property | Value |
|---|---|
| Exposed Port | `5002:8080` |
| Database | `DockerGradePortalDb` |
| Responsibilities | MVC UI for grade CRUD; fetches student data from `students-mvc` via HTTP |
| Depends On | `sqlserver`, `students-mvc` |
| Students API URL | Configured via `StudentsApi__BaseUrl=http://students-mvc:8080` |

### Inter-Service Communication Flow

```
grades-mvc  ──HTTP GET──►  students-mvc/api/students        →  List all students
grades-mvc  ──HTTP GET──►  students-mvc/api/students/{id}   →  Get single student by ID
```

The Grades service uses a typed `HttpClient` (`IStudentService` / `StudentService`) registered via `AddHttpClient<IStudentService, StudentService>()` in `Program.cs`. It calls the Students REST API at `/api/students` and `/api/students/{id}`.

---

## Database Schema

### `DockerStudentPortalDb` — Students Table

| Column | Type | Constraints |
|---|---|---|
| `Id` | int | Primary Key, Identity(1,1) |
| `FirstName` | nvarchar(50) | NOT NULL |
| `LastName` | nvarchar(50) | NOT NULL |
| `Email` | nvarchar(100) | NOT NULL, Unique Index |
| `DateOfBirth` | date | NOT NULL |
| `EnrollmentDate` | date | NOT NULL |

### `DockerGradePortalDb` — Grades Table

| Column | Type | Constraints |
|---|---|---|
| `Id` | int | Primary Key, Identity(1,1) |
| `StudentId` | int | NOT NULL, Indexed (logical reference — no FK constraint) |
| `CourseName` | nvarchar(100) | NOT NULL |
| `Score` | float | NOT NULL |
| `GradeDate` | date | NOT NULL |
| `Notes` | nvarchar(500) | NULLABLE |

---

## How to Run

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (with WSL 2 or Hyper-V backend on Windows)
- [.NET 9 SDK](https://dotnet.microsoft.com/download) (for local development without Docker)

### Run with Docker Compose

```bash
# Navigate to the project root (where docker-compose.yml lives)
cd SchoolPortal

# Build and start all 3 containers in detached mode
docker compose up --build -d

# Check container status
docker compose ps

# Follow live logs across all containers
docker compose logs -f

# Follow logs for a specific service
docker compose logs -f students-mvc
docker compose logs -f grades-mvc
```

### Access the Applications

| Service | URL |
|---|---|
| Students Portal (MVC) | http://localhost:5001 |
| Grades Portal (MVC) | http://localhost:5002 |
| Students Swagger API | http://localhost:5001/swagger |
| SQL Server | `localhost,1433` — SA / `Reham@1234` |

### Run Locally (without Docker)

Each service can run standalone against a local SQL Server instance:

```bash
# Terminal 1 — Students service
cd SchoolPortal.Students
dotnet run

# Terminal 2 — Grades service
cd SchoolPortal.Grades
dotnet run
```

> **Note:** Update `appsettings.Development.json` in each project to point at your local SQL Server instance, and set `StudentsApi:BaseUrl` in the Grades service to `http://localhost:5001` (or whichever port Students is running on locally).

### Apply Migrations Manually

EF Core migrations are auto-generated under each service's `Migrations/` folder. To apply them manually:

```bash
# Students service
cd SchoolPortal.Students
dotnet ef database update

# Grades service
cd SchoolPortal.Grades
dotnet ef database update
```

### Stop Containers

```bash
docker compose down           # Stop and remove containers (data volume preserved)
docker compose down -v        # Stop, remove containers AND volume (data loss!)
```

---

## API Reference

The Students service exposes a full RESTful API at `/api/students`, documented interactively at `http://localhost:5001/swagger`.

| Method | Endpoint | Description | Success Response |
|---|---|---|---|
| `GET` | `/api/students` | List all students (ordered by last name) | `200 OK` |
| `GET` | `/api/students/{id}` | Get student by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/students` | Create a new student | `201 Created` |
| `PUT` | `/api/students/{id}` | Update an existing student | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/students/{id}` | Delete a student | `204 No Content` / `404 Not Found` |

> Email uniqueness is enforced — `POST` and `PUT` return `409 Conflict` if a duplicate email is detected.

### Example API Calls

```bash
# List all students
curl http://localhost:5001/api/students

# Get student by ID
curl http://localhost:5001/api/students/1

# Create a new student
curl -X POST http://localhost:5001/api/students \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Sara",
    "lastName": "Ahmed",
    "email": "sara.ahmed@school.edu",
    "dateOfBirth": "2005-06-20",
    "enrollmentDate": "2026-01-15"
  }'

# Update a student
curl -X PUT http://localhost:5001/api/students/1 \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Sara",
    "lastName": "Ahmed",
    "email": "sara.newemail@school.edu",
    "dateOfBirth": "2005-06-20",
    "enrollmentDate": "2026-01-15"
  }'

# Delete a student
curl -X DELETE http://localhost:5001/api/students/1
```

---

## Environment Configuration

The project uses ASP.NET Core's environment-based configuration layering:

| File | Environment | Purpose |
|---|---|---|
| `appsettings.json` | All | Base configuration and local development connection strings |
| `appsettings.Development.json` | Development | Overrides for local development (verbose logging, etc.) |
| `appsettings.Docker.json` | Docker | Docker-network connection strings (uses `sqlserver` hostname) |

Configuration is selected by setting `ASPNETCORE_ENVIRONMENT` in `docker-compose.yml`. When set to `Docker`, ASP.NET Core automatically merges `appsettings.Docker.json` on top of the base `appsettings.json`.

### Key Environment Variables (set in `docker-compose.yml`)

| Variable | Service | Description |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Both | Set to `Docker` — loads `appsettings.Docker.json` |
| `ASPNETCORE_URLS` | Both | Binds the app to `http://+:8080` inside the container |
| `ConnectionStrings__DefaultConnection` | Both | Overrides the EF Core SQL Server connection string |
| `StudentsApi__BaseUrl` | Grades only | Base URL for the Students REST API (`http://students-mvc:8080`) |
| `SA_PASSWORD` | SQL Server | System administrator password |
| `ACCEPT_EULA` | SQL Server | Accepts the SQL Server license agreement (`Y`) |

### Local Development Connection Strings

**Students** (`appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER; Database=DockerStudentPortalDb; User Id=YOUR_USER; Password=YOUR_PASSWORD; TrustServerCertificate=True;"
  }
}
```

**Grades** (`appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER; Database=DockerGradePortalDb; Trusted_Connection=True; TrustServerCertificate=True;"
  },
  "StudentsApi": {
    "BaseUrl": "http://localhost:5001"
  }
}
```

---

## Summary

This project demonstrates a clean microservices architecture with:

- **Two independent ASP.NET Core MVC applications** (Students + Grades) each owning their own SQL Server database
- **RESTful inter-service communication** via HTTP using a typed `HttpClient` (`IStudentService`)
- **Container orchestration** with Docker Compose across 3 containers on a shared bridge network
- **Code-first database migrations** via Entity Framework Core 9
- **API documentation** with Swagger / OpenAPI (Students service)
- **Resilient database connections** with EF Core retry logic for container startup ordering

It serves as both a functional student grades management system and a reference architecture for learning microservices patterns with .NET 9 and Docker.




