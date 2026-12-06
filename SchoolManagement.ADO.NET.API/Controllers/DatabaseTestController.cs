
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.ADO.NET.API.Data;

namespace SchoolManagement.ADO.NET.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseTestController : ControllerBase
{
    private readonly DbConnectionFactory _connectionFactory;

    public DatabaseTestController(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT DB_NAME()";

            var databaseName = await command.ExecuteScalarAsync();

            return Ok(new
            {
                message = "ADO.NET database connection successful.",
                database = databaseName
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Database connection failed.",
                error = ex.Message
            });
        }
    }
}
