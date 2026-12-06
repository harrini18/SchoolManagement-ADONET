
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolManagement.ADO.NET.API.Data;
using SchoolManagement.ADO.NET.API.Models;

namespace SchoolManagement.ADO.NET.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student,Teacher")]
public class AcademicRecordsController : ControllerBase
{
    private readonly DbConnectionFactory _connectionFactory;

    public AcademicRecordsController(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            throw new UnauthorizedAccessException("Invalid user identity.");
        }

        return id;
    }

    private async Task<int?> GetStudentId(
        SqlConnection connection, int userId)
    {
        await using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT StudentId FROM StudentRecords WHERE UserId = @UserId";

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        var result = await command.ExecuteScalarAsync();

        return result == null || result == DBNull.Value
            ? null
            : Convert.ToInt32(result);
    }

    private async Task<int?> GetTeacherId(
        SqlConnection connection, int userId)
    {
        await using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT TeacherId FROM TeacherRecords WHERE UserId = @UserId";

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        var result = await command.ExecuteScalarAsync();

        return result == null || result == DBNull.Value
            ? null
            : Convert.ToInt32(result);
    }

    // Students see their own records.
    // Teachers see records they created.
    [HttpGet]
    public async Task<IActionResult> GetRecords()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        int userId = GetUserId();

        string role = User.FindFirstValue(ClaimTypes.Role) ?? "";

        string sql;
        int relatedId;

        if (role == "Student")
        {
            var studentId = await GetStudentId(connection, userId);

            if (studentId == null)
                return NotFound(new { message = "Student record not found." });

            relatedId = studentId.Value;

            sql = @"
                SELECT RecordId, StudentId, TeacherId, Subject,
                       Marks, Grade, AcademicYear, CreatedAt
                FROM AcademicRecords
                WHERE StudentId = @RelatedId
                ORDER BY CreatedAt DESC";
        }
        else if (role == "Teacher")
        {
            var teacherId = await GetTeacherId(connection, userId);

            if (teacherId == null)
                return NotFound(new { message = "Teacher record not found." });

            relatedId = teacherId.Value;

            sql = @"
                SELECT RecordId, StudentId, TeacherId, Subject,
                       Marks, Grade, AcademicYear, CreatedAt
                FROM AcademicRecords
                WHERE TeacherId = @RelatedId
                ORDER BY CreatedAt DESC";
        }
        else
        {
            return Forbid();
        }

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@RelatedId", SqlDbType.Int).Value = relatedId;

        var records = new List<object>();

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            records.Add(new
            {
                recordId = reader.GetInt32(0),
                studentId = reader.GetInt32(1),
                teacherId = reader.GetInt32(2),
                subject = reader.GetString(3),
                marks = reader.GetDecimal(4),
                grade = reader.GetString(5),
                academicYear = reader.GetString(6),
                createdAt = reader.GetDateTime(7)
            });
        }

        return Ok(records);
    }

    // Get one record, only if it belongs to the logged-in user.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRecord(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        int userId = GetUserId();
        string role = User.FindFirstValue(ClaimTypes.Role) ?? "";

        string sql;
        int relatedId;

        if (role == "Student")
        {
            var studentId = await GetStudentId(connection, userId);

            if (studentId == null)
                return NotFound();

            relatedId = studentId.Value;

            sql = @"
                SELECT RecordId, StudentId, TeacherId, Subject,
                       Marks, Grade, AcademicYear, CreatedAt
                FROM AcademicRecords
                WHERE RecordId = @RecordId AND StudentId = @RelatedId";
        }
        else if (role == "Teacher")
        {
            var teacherId = await GetTeacherId(connection, userId);

            if (teacherId == null)
                return NotFound();

            relatedId = teacherId.Value;

            sql = @"
                SELECT RecordId, StudentId, TeacherId, Subject,
                       Marks, Grade, AcademicYear, CreatedAt
                FROM AcademicRecords
                WHERE RecordId = @RecordId AND TeacherId = @RelatedId";
        }
        else
        {
            return Forbid();
        }

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@RecordId", SqlDbType.Int).Value = id;
        command.Parameters.Add("@RelatedId", SqlDbType.Int).Value = relatedId;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound(new { message = "Academic record not found." });

        return Ok(new
        {
            recordId = reader.GetInt32(0),
            studentId = reader.GetInt32(1),
            teacherId = reader.GetInt32(2),
            subject = reader.GetString(3),
            marks = reader.GetDecimal(4),
            grade = reader.GetString(5),
            academicYear = reader.GetString(6),
            createdAt = reader.GetDateTime(7)
        });
    }

    // Only teachers can create records.
    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> CreateRecord(
        AcademicRecordRequest request)
    {
        if (request.StudentId <= 0 ||
            string.IsNullOrWhiteSpace(request.Subject) ||
            string.IsNullOrWhiteSpace(request.Grade) ||
            string.IsNullOrWhiteSpace(request.AcademicYear) ||
            request.Marks < 0 || request.Marks > 100)
        {
            return BadRequest(new { message = "Invalid academic record details." });
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var teacherId = await GetTeacherId(connection, GetUserId());

        if (teacherId == null)
            return NotFound(new { message = "Teacher record not found." });

        await using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO AcademicRecords
                (StudentId, TeacherId, Subject, Marks, Grade, AcademicYear)
            VALUES
                (@StudentId, @TeacherId, @Subject, @Marks, @Grade, @AcademicYear);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        command.Parameters.Add("@StudentId", SqlDbType.Int).Value =
            request.StudentId;

        command.Parameters.Add("@TeacherId", SqlDbType.Int).Value =
            teacherId.Value;

        command.Parameters.Add("@Subject", SqlDbType.NVarChar, 100).Value =
            request.Subject.Trim();

        command.Parameters.Add("@Marks", SqlDbType.Decimal).Value =
            request.Marks;

        command.Parameters["@Marks"].Precision = 5;
        command.Parameters["@Marks"].Scale = 2;

        command.Parameters.Add("@Grade", SqlDbType.NVarChar, 5).Value =
            request.Grade.Trim();

        command.Parameters.Add("@AcademicYear", SqlDbType.NVarChar, 20).Value =
            request.AcademicYear.Trim();

        try
        {
            int recordId = Convert.ToInt32(await command.ExecuteScalarAsync());

            return Ok(new
            {
                message = "Academic record created successfully.",
                recordId
            });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new { message = "The specified student does not exist." });
        }
    }

    // Only the teacher who created the record can update it.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> UpdateRecord(
        int id, AcademicRecordRequest request)
    {
        if (request.StudentId <= 0 ||
            string.IsNullOrWhiteSpace(request.Subject) ||
            string.IsNullOrWhiteSpace(request.Grade) ||
            string.IsNullOrWhiteSpace(request.AcademicYear) ||
            request.Marks < 0 || request.Marks > 100)
        {
            return BadRequest(new { message = "Invalid academic record details." });
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var teacherId = await GetTeacherId(connection, GetUserId());

        if (teacherId == null)
            return NotFound(new { message = "Teacher record not found." });

        await using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE AcademicRecords
            SET StudentId = @StudentId,
                Subject = @Subject,
                Marks = @Marks,
                Grade = @Grade,
                AcademicYear = @AcademicYear
            WHERE RecordId = @RecordId AND TeacherId = @TeacherId";

        command.Parameters.Add("@StudentId", SqlDbType.Int).Value =
            request.StudentId;

        command.Parameters.Add("@Subject", SqlDbType.NVarChar, 100).Value =
            request.Subject.Trim();

        command.Parameters.Add("@Marks", SqlDbType.Decimal).Value =
            request.Marks;

        command.Parameters["@Marks"].Precision = 5;
        command.Parameters["@Marks"].Scale = 2;

        command.Parameters.Add("@Grade", SqlDbType.NVarChar, 5).Value =
            request.Grade.Trim();

        command.Parameters.Add("@AcademicYear", SqlDbType.NVarChar, 20).Value =
            request.AcademicYear.Trim();

        command.Parameters.Add("@RecordId", SqlDbType.Int).Value = id;
        command.Parameters.Add("@TeacherId", SqlDbType.Int).Value =
            teacherId.Value;

        try
        {
            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
                return NotFound(new { message = "Academic record not found." });

            return Ok(new { message = "Academic record updated successfully." });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new { message = "The specified student does not exist." });
        }
    }

    // Only the teacher who created the record can delete it.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> DeleteRecord(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var teacherId = await GetTeacherId(connection, GetUserId());

        if (teacherId == null)
            return NotFound(new { message = "Teacher record not found." });

        await using var command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM AcademicRecords
            WHERE RecordId = @RecordId AND TeacherId = @TeacherId";

        command.Parameters.Add("@RecordId", SqlDbType.Int).Value = id;
        command.Parameters.Add("@TeacherId", SqlDbType.Int).Value =
            teacherId.Value;

        int rows = await command.ExecuteNonQueryAsync();

        if (rows == 0)
            return NotFound(new { message = "Academic record not found." });

        return Ok(new { message = "Academic record deleted successfully." });
    }
}
