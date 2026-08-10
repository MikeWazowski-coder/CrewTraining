using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages;

public class MethodologistModel : PageModel
{
    public IActionResult OnGet()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            return RedirectToPage("/Account/Login");
        return Page();
    }
}
