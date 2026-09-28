using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages.Account;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Login { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return Page();
        }

        using var client = new HttpClient();
        var response = await client.PostAsJsonAsync("https://localhost:7238/api/auth/login", new
        {
            Login,
            Password
        });

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonDocument.Parse(content).RootElement;
            var token = result.GetProperty("token").GetString();
            var userId = result.GetProperty("userId").GetString();
            var role = result.GetProperty("role").GetString();
            var startPage = result.GetProperty("startPage").GetString();
            var firstName = result.GetProperty("firstName").GetString();
            var lastName = result.GetProperty("lastName").GetString();

            HttpContext.Session.SetString("UserLogin", Login);
            HttpContext.Session.SetString("JwtToken", token ?? "");
            HttpContext.Session.SetString("UserId", userId ?? "");
            HttpContext.Session.SetString("UserRole", role ?? "crew_member");
            HttpContext.Session.SetString("UserFirstName", firstName ?? "");
            HttpContext.Session.SetString("UserLastName", lastName ?? "");
            HttpContext.Session.SetString("LoginTime", DateTime.UtcNow.ToString());

            return Redirect(startPage ?? "/Training");
        }
        else if ((int)response.StatusCode == 429)
        {
            ErrorMessage = "Слишком много попыток входа. Попробуйте через минуту.";
            return Page();
        }

        ErrorMessage = "Неверный логин или пароль";
        return Page();
    }
}
