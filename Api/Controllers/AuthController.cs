using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Api.Models;
using Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("auth")]
public class AuthController(IConfiguration configuration, JwtSettings jwtSettings) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var adminUsername = configuration["Authentication:AdminUsername"];
        var adminPassword = configuration["Authentication:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminUsername) || string.IsNullOrWhiteSpace(adminPassword))
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                "Admin login is not configured. Set Authentication:AdminUsername and Authentication:AdminPassword.");

        var passwordMatches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(request.Password), Encoding.UTF8.GetBytes(adminPassword));
        if (!string.Equals(request.Username, adminUsername, StringComparison.Ordinal) || !passwordMatches)
            return Unauthorized();

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey));
        var expiresAt = DateTime.UtcNow.AddHours(1);
        var token = new JwtSecurityToken(
            jwtSettings.Issuer,
            jwtSettings.Audience,
            [new Claim(ClaimTypes.Name, adminUsername), new Claim(ClaimTypes.Role, "Admin")],
            expires: expiresAt,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), tokenType = "Bearer", expiresAtUtc = expiresAt });
    }
}
