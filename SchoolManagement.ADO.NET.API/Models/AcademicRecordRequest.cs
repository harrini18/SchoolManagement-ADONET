
namespace SchoolManagement.ADO.NET.API.Models;

public class AcademicRecordRequest
{
    public int StudentId { get; set; }

    public string Subject { get; set; } = string.Empty;

    public decimal Marks { get; set; }

    public string Grade { get; set; } = string.Empty;

    public string AcademicYear { get; set; } = string.Empty;
}
