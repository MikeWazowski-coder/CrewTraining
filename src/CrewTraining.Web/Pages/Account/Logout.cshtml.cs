using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages.Account;

public class LogoutModel : PageModel
{
    public IActionResult OnPost()
    {
        // Удаляем сессию
        HttpContext.Session.Clear();
        
        // Редирект с prevent-cache чтобы нельзя было вернуться назад
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";
        
        return RedirectToPage("/Account/Login");
    }
}
