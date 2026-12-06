
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.ADO.NET.API.Data;
using SchoolManagement.ADO.NET.API.Models;

namespace SchoolManagement.ADO.NET.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly DbConnectionFactory _connectionFactory;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthController(
        DbConnectionFactory connectionFactory,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _connectionFactory = connectionFactory;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterStudentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.AdmissionNumber) ||
            string.IsNullOrWhiteSpace(request.GradeLevel) ||
            string.IsNullOrWhiteSpace(request.Section))
        {
            return BadRequest(new { message = "All fields are required." });
        }

        if (!request.Email.Contains('@') || request.Password.Length < 8)
        {
            return BadRequest(new
            {
                message = "Enter a valid email and a password of at least 8 characters."
            });
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Role = "Student",
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user, request.Password);

        try
        {
            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var transaction =
                await connection.BeginTransactionAsync();

            int userId;

            await using (var userCommand = connection.CreateCommand())
            {
                userCommand.Transaction =
                    (SqlTransaction)transaction;

                userCommand.CommandText = @"
                    INSERT INTO Users
                        (FullName, Email, PasswordHash, Role, IsActive)
                    VALUES
                        (@FullName, @Email, @PasswordHash, 'Student', 1);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                userCommand.Parameters.AddWithValue(
                    "@FullName", user.FullName);

                userCommand.Parameters.AddWithValue(
                    "@Email", user.Email);

                userCommand.Parameters.AddWithValue(
                    "@PasswordHash", user.PasswordHash);

                userId = Convert.ToInt32(
                    await userCommand.ExecuteScalarAsync());
            }

            await using (var studentCommand = connection.CreateCommand())
            {
                studentCommand.Transaction =
                    (SqlTransaction)transaction;

                studentCommand.CommandText = @"
                    INSERT INTO StudentRecords
                        (UserId, AdmissionNumber, GradeLevel, Section)
                    VALUES
                        (@UserId, @AdmissionNumber, @GradeLevel, @Section);";

                studentCommand.Parameters.AddWithValue("@UserId", userId);
                studentCommand.Parameters.AddWithValue(
                    "@AdmissionNumber", request.AdmissionNumber.Trim());
                studentCommand.Parameters.AddWithValue(
                    "@GradeLevel", request.GradeLevel.Trim());
                studentCommand.Parameters.AddWithValue(
                    "@Section", request.Section.Trim());

                await studentCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Student registration successful.",
                userId,
                fullName = user.FullName,
                email = user.Email,
                role = user.Role
            });
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            return Conflict(new
            {
                message = "The email or admission number is already registered."
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                message = "Registration failed due to a server error."
            });
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Email and password are required."
            });
        }

        try
        {
            User? user = null;

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT UserId, FullName, Email, PasswordHash, Role, IsActive
                    FROM Users
                    WHERE Email = @Email;";

                command.Parameters.AddWithValue(
                    "@Email", request.Email.Trim().ToLowerInvariant());

                await using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    user = new User
                    {
                        UserId = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        PasswordHash = reader.GetString(3),
                        Role = reader.GetString(4),
                        IsActive = reader.GetBoolean(5)
                    };
                }
            }

            if (user == null || !user.IsActive)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                message = "Login successful.",
                token,
                user = new
                {
                    user.UserId,
                    user.FullName,
                    user.Email,
                    user.Role
                }
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                message = "Login failed due to a server error."
            });
        }
    }

    private string GenerateJwtToken(User user)
    {
        var key = _configuration["Jwt:Key"]!;
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];

        var expiryMinutes = int.TryParse(
            _configuration["Jwt:ExpiryMinutes"],
            out var minutes) ? minutes : 60;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
