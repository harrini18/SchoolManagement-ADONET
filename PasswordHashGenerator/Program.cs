using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<TestUser>();

var user = new TestUser
{
    UserId = 2,
    Email = "app2.teacher.test@example.com"
};

string password = "Teacher@12345";

string hash = hasher.HashPassword(user, password);

Console.WriteLine("Generated password hash:");
Console.WriteLine(hash);

public class TestUser
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
}
