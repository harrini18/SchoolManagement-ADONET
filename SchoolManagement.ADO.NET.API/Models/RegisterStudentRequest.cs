
namespace SchoolManagement.ADO.NET.API.Models;

public class RegisterStudentRequest
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string AdmissionNumber { get; set; } = string.Empty;

    public string GradeLevel { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;
}
