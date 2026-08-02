using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrewTraining.Infrastructure.Persistence;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public AuthController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Login == request.Login && u.IsActive);

        if (user == null)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        // Временная проверка пароля
        if (request.Password != "123456")
            return Unauthorized(new { message = "Неверный логин или пароль" });

        return Ok(new
        {
            token = "temp-jwt-token",
            login = user.Login,
            firstName = user.FirstName,
            lastName = user.LastName
        });
    }
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
