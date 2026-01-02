using AuthService.Models;
using AuthService.Services.Definitions;
using System.Security.Cryptography;
using System.Text;

namespace AuthService.Services.Implementations;

public class InMemoryUserService : IUserService
{
    private readonly List<User> _users = [
        new User
        {
            Username = "Admin",
            Salt = "03M8DIf7WcHTSOKt7dXBag==",
            PasswordHash = HashPassword("Password", "03M8DIf7WcHTSOKt7dXBag==")
        }
    ];

    public bool AddUser(string username, string password)
    {
        if (_users.Any(u => u.Username == username))
            return false;

        var salt = GenerateSalt();
        var hash = HashPassword(password, salt);

        _users.Add(new User { Username = username, Salt = salt, PasswordHash = hash });
        return true;
    }

    public User? ValidateUser(string username, string password)
    {
        var user = _users.FirstOrDefault(u => u.Username == username);
        if (user == null) return null;

        var hash = HashPassword(password, user.Salt);
        return hash == user.PasswordHash ? user : null;
    }

    public IEnumerable<User> GetAllUsers()
    {
        return _users;
    }

    private static string GenerateSalt()
    {
        var bytes = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    private static string HashPassword(string password, string salt)
    {
        var combined = Encoding.UTF8.GetBytes(password + salt);
        var hash = SHA256.HashData(combined);
        return Convert.ToBase64String(hash);
    }
}