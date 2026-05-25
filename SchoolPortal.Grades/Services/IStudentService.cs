// ═══════════════════════════════════════════════════════════════
// IStudentService — Interface for Students API Client
// ═══════════════════════════════════════════════════════════════
// Abstraction over HTTP calls to the Students microservice.
// Implemented by StudentService using a typed HttpClient.
// ═══════════════════════════════════════════════════════════════




using SchoolPortal.Grades.DTOs;

namespace SchoolPortal.Grades.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync();  // GET /students/getall
    Task<StudentDto>? GetStudentByIdAsync(int id);          // GET /students/getbyid/{id}
}   