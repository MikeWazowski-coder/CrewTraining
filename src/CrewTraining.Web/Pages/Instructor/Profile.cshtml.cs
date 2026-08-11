using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages.Instructor;

public class ProfileModel : PageModel
{
    public IActionResult OnGet()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            return RedirectToPage("/Account/Login");
        return Page();
    }
}
