
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using SchoolManagement.ADO.NET.API.Controllers;
using SchoolManagement.ADO.NET.API.Data;
using SchoolManagement.ADO.NET.API.Models;
using System.Reflection;

namespace SchoolManagement.ADO.NET.Tests;

public class ControllerValidationTests
{
    private readonly Mock<IPasswordHasher<User>> _passwordHasher;
    private readonly DbConnectionFactory _connectionFactory;
    private readonly IConfiguration _configuration;

    public ControllerValidationTests()
    {
        _passwordHasher = new Mock<IPasswordHasher<User>>();

        _configuration = new ConfigurationBuilder().Build();

        _connectionFactory = new DbConnectionFactory(_configuration);
    }

    [Fact]
    public async Task Register_MissingRequiredFields_ReturnsBadRequest()
    {
        var controller = new AuthController(
            _connectionFactory,
            _passwordHasher.Object,
            _configuration);

        var request = new RegisterStudentRequest();

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);

        _passwordHasher.Verify(
            x => x.HashPassword(
                It.IsAny<User>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Register_InvalidEmail_ReturnsBadRequest()
    {
        var controller = new AuthController(
            _connectionFactory,
            _passwordHasher.Object,
            _configuration);

        var request = new RegisterStudentRequest
        {
            FullName = "Test Student",
            Email = "invalid-email",
            Password = "Student@123",
            AdmissionNumber = "TEST001",
            GradeLevel = "10",
            Section = "A"
        };

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);

        _passwordHasher.Verify(
            x => x.HashPassword(
                It.IsAny<User>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Register_ShortPassword_ReturnsBadRequest()
    {
        var controller = new AuthController(
            _connectionFactory,
            _passwordHasher.Object,
            _configuration);

        var request = new RegisterStudentRequest
        {
            FullName = "Test Student",
            Email = "student@example.com",
            Password = "short",
            AdmissionNumber = "TEST002",
            GradeLevel = "10",
            Section = "A"
        };

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void RegisterRequest_DoesNotExposeRoleProperty()
    {
        var roleProperty = typeof(RegisterStudentRequest)
            .GetProperty(
                "Role",
                BindingFlags.Public | BindingFlags.Instance);

        Assert.Null(roleProperty);
    }

    [Fact]
    public async Task Login_EmptyCredentials_ReturnsBadRequest()
    {
        var controller = new AuthController(
            _connectionFactory,
            _passwordHasher.Object,
            _configuration);

        var request = new LoginRequest();

        var result = await controller.Login(request);

        Assert.IsType<BadRequestObjectResult>(result);

        _passwordHasher.Verify(
            x => x.VerifyHashedPassword(
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateRecord_MarksAbove100_ReturnsBadRequest()
    {
        var controller = new AcademicRecordsController(
            _connectionFactory);

        var request = new AcademicRecordRequest
        {
            StudentId = 1,
            Subject = "Mathematics",
            Marks = 101,
            Grade = "A",
            AcademicYear = "2026-2027"
        };

        var result = await controller.CreateRecord(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreateRecord_NegativeMarks_ReturnsBadRequest()
    {
        var controller = new AcademicRecordsController(
            _connectionFactory);

        var request = new AcademicRecordRequest
        {
            StudentId = 1,
            Subject = "Mathematics",
            Marks = -1,
            Grade = "A",
            AcademicYear = "2026-2027"
        };

        var result = await controller.CreateRecord(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreateRecord_MissingSubject_ReturnsBadRequest()
    {
        var controller = new AcademicRecordsController(
            _connectionFactory);

        var request = new AcademicRecordRequest
        {
            StudentId = 1,
            Subject = " ",
            Marks = 90,
            Grade = "A",
            AcademicYear = "2026-2027"
        };

        var result = await controller.CreateRecord(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
