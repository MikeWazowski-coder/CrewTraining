using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CrewTraining.Infrastructure.Persistence;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _dbContext.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Login == request.Login && u.IsActive);

        if (user == null)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        bool passwordValid;
        try
        {
            passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        }
        catch
        {
            passwordValid = user.PasswordHash == request.Password;
        }

        if (!passwordValid)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        var role = await _dbContext.Roles.FindAsync(user.RoleId);
        var token = GenerateJwtToken(user.Id.ToString(), user.Login ?? user.Email, role?.Name ?? "crew_member", user.Department?.Name);

        var startPage = role?.Name switch
        {
            "instructor" => "/Instructor",
            "department_head" or "department_deputy" => "/Department",
            "methodologist" => "/Methodologist",
            "admin" => "/Admin",
            _ => "/Training"
        };

        return Ok(new
        {
            token,
            userId = user.Id,
            login = user.Login,
            firstName = user.FirstName,
            lastName = user.LastName,
            role = role?.Name,
            department = user.Department?.Name,
            startPage
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (await _dbContext.Users.AnyAsync(u => u.Login == request.Login))
            return BadRequest(new { message = "Пользователь с таким логином уже существует" });

        var user = new CrewTraining.Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            Login = request.Login,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            RoleId = Guid.Parse("67fee29d-840b-4e6a-b0b4-0139ae186d8a"),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Пользователь зарегистрирован", login = user.Login });
    }

    private string GenerateJwtToken(string userId, string login, string role, string? department)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key not configured")));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, login),
            new(ClaimTypes.Role, role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrEmpty(department))
            claims.Add(new Claim("department", department));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "CrewTraining",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
