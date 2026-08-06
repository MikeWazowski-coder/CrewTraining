using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrewTraining.Web.Pages.Account;

public class LogoutModel : PageModel
{
    public IActionResult OnPost()
    {
        return RedirectToPage("/Account/Login");
    }
}
