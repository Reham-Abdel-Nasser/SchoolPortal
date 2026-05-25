// ═══════════════════════════════════════════════════════════════
// StudentService — HTTP Client for Students Microservice
// ═══════════════════════════════════════════════════════════════
// Typed HttpClient implementation of IStudentService. Calls the
// Students service endpoints (students/getall, students/getbyid/{id})
// and deserializes JSON responses into StudentDto records. The
// base URL and JSON acceptance header are configured in Program.cs
// via AddHttpClient.
// ═══════════════════════════════════════════════════════════════


using SchoolPortal.Grades.DTOs;

namespace SchoolPortal.Grades.Services;

public class StudentService(HttpClient httpClient) : IStudentService
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync()
    {
        var students = await _httpClient.GetFromJsonAsync<IReadOnlyList<StudentDto>>("students/getall");
        return students ?? []; 
    }
    public Task<StudentDto>? GetStudentByIdAsync(int id)
    {
        return _httpClient.GetFromJsonAsync<StudentDto>($"students/getbyid/{id}")!;
    }
}