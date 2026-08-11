using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrewTraining.Infrastructure.Persistence;
using CrewTraining.Domain.Entities;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public UsersController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Фамилия, имя и email обязательны" });

        if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email))
            return BadRequest(new { message = "Пользователь с таким email уже существует" });

        var login = string.IsNullOrWhiteSpace(request.Login)
    ? GenerateLogin(request.LastName, request.FirstName, request.MiddleName)
    : request.Login;
        var password = GeneratePassword(request.FirstName, request.LastName, request.MiddleName);

        var creator = await _dbContext.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == request.CreatedByUserId);

        if (creator == null)
            return BadRequest(new { message = "Создатель не найден" });

        var roleName = request.Role switch
        {
            "instructor" => "instructor",
            "crew_member" => "crew_member",
            _ => throw new ArgumentException("Неверная роль")
        };

        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Login = login,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            RoleId = role!.Id,
            DepartmentId = creator.DepartmentId,
            InstructorId = roleName == "crew_member" ? request.CreatedByUserId : null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Пользователь успешно создан",
            login = user.Login,
            password,
            firstName = user.FirstName,
            lastName = user.LastName
        });
    }

    [HttpPost("promote")]
    public async Task<IActionResult> PromoteUser([FromBody] PromoteRequest request)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Login == request.Login);
        if (user == null)
            return BadRequest(new { message = "Пользователь не найден" });

        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == request.NewRole);
        if (role == null)
            return BadRequest(new { message = "Роль не найдена" });

        user.RoleId = role.Id;
        user.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Роль обновлена", login = user.Login, newRole = request.NewRole });
    }

    private string GenerateLogin(string lastName, string firstName, string? middleName)
    {
        var login = Transliterate(lastName.ToLower());
        if (!string.IsNullOrEmpty(firstName))
            login += "_" + Transliterate(firstName.Substring(0, 1).ToLower());
        if (!string.IsNullOrEmpty(middleName))
            login += Transliterate(middleName.Substring(0, 1).ToLower());
        return login;
    }

    private string GeneratePassword(string firstName, string lastName, string? middleName)
    {
        var random = new Random();
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string special = "!#$%&*+-=?@_";

        var password = new StringBuilder();
        password.Append(upper[random.Next(upper.Length)]);
        password.Append(upper[random.Next(upper.Length)]);
        password.Append(lower[random.Next(lower.Length)]);
        password.Append(lower[random.Next(lower.Length)]);
        password.Append(digits[random.Next(digits.Length)]);
        password.Append(digits[random.Next(digits.Length)]);
        password.Append(special[random.Next(special.Length)]);
        password.Append(special[random.Next(special.Length)]);

        var chars = password.ToString().ToCharArray();
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }

    private static string Transliterate(string text)
    {
        return text
            .Replace("а", "a").Replace("б", "b").Replace("в", "v").Replace("г", "g")
            .Replace("д", "d").Replace("е", "e").Replace("ё", "e").Replace("ж", "zh")
            .Replace("з", "z").Replace("и", "i").Replace("й", "y").Replace("к", "k")
            .Replace("л", "l").Replace("м", "m").Replace("н", "n").Replace("о", "o")
            .Replace("п", "p").Replace("р", "r").Replace("с", "s").Replace("т", "t")
            .Replace("у", "u").Replace("ф", "f").Replace("х", "h").Replace("ц", "ts")
            .Replace("ч", "ch").Replace("ш", "sh").Replace("щ", "sch").Replace("ъ", "")
            .Replace("ы", "y").Replace("ь", "").Replace("э", "e").Replace("ю", "yu")
            .Replace("я", "ya");
    }
}

public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Login { get; set; }
    public string Role { get; set; } = "crew_member";
    public Guid CreatedByUserId { get; set; }
}

public class PromoteRequest
{
    public string Login { get; set; } = string.Empty;
    public string NewRole { get; set; } = "instructor";
}
