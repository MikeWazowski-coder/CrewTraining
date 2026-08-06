using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages;

public class TrainingModel : PageModel
{
    public IActionResult OnGet()
    {
        var loginTime = HttpContext.Session.GetString("LoginTime");
        if (string.IsNullOrEmpty(loginTime))
            return RedirectToPage("/Account/Login");

        if ((DateTime.UtcNow - DateTime.Parse(loginTime)).TotalHours > 1)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Account/Login");
        }

        return Page();
    }
}
