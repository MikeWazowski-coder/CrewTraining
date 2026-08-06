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
            // Сохраняем сессию на 1 час
            HttpContext.Session.SetString("UserLogin", Login);
            HttpContext.Session.SetString("LoginTime", DateTime.UtcNow.ToString());
            
            return RedirectToPage("/Training");
        }

        ErrorMessage = "Неверный логин или пароль";
        return Page();
    }
}
