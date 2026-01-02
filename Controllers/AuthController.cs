using AuthService.Models;
using AuthService.Services.Definitions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(IConfiguration config, IUserService userService) : ControllerBase
{
    private readonly IConfiguration _config = config;
    private readonly IUserService _userService = userService;

    [HttpPost("login")]
    public IActionResult Login([FromBody] UserRequest request)
    {
        var user = _userService.ValidateUser(request.Username, request.Password);
        if (user == null)
            return Unauthorized();

        var role = user.Username.Equals("Admin") ? "Admin" : "User";

        var token = GenerateJwtToken(request.Username, role);

        return Ok(new { access_token = token });
    }

    #region  Private Methods

    private string GenerateJwtToken(string username, string role)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["AccessTokenKey"]!)
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddSeconds(
                int.Parse(jwtSettings["AccessTokenExpirySeconds"]!)
            ),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion

}
