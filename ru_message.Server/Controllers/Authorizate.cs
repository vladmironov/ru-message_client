using Microsoft.AspNetCore.Mvc;
using Npgsql;
using ru_message.Shared.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace ru_message.Server.Controllers;

[ApiController]
[Route("api/Authorizate")]
public class AuthorizateController : ControllerBase
{
    private readonly IdbConnect _idbConnect;
    private readonly IConfiguration _config;
    // private readonly IWebHostEnvironment _env;

    public AuthorizateController(IdbConnect idbConnect, IConfiguration config)
    {
        _idbConnect = idbConnect;
        _config = config;
        // _env = env;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        var user = await _idbConnect.GetUserByLogin(request.Login);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return Unauthorized("Неверный логин или пароль");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.User_Id?.ToString() ?? ""),
            new Claim(ClaimTypes.Name, user.Username?.ToString() ?? user.Email ?? "")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12), 
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        Response.Cookies.Append("access_token", tokenString, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddHours(12),
            Path = "/"
        });

        return Ok(new { token = tokenString });
    }
}