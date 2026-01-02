namespace AuthService.Models;

public class User
{
    public string Username { get; set; } = default!;
    public string Salt { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
}