using AuthService.Models;

namespace AuthService.Services.Definitions;

public interface IUserService
{
    bool AddUser(string username, string password);
    User? ValidateUser(string username, string password);
    IEnumerable<User> GetAllUsers();
}