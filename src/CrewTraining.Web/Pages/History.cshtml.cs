using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages;

public class HistoryModel : PageModel
{
    public IActionResult OnGet()
    {
        var loginTime = HttpContext.Session.GetString("LoginTime");
        if (string.IsNullOrEmpty(loginTime))
            return RedirectToPage("/Account/Login");

        return Page();
    }
}
