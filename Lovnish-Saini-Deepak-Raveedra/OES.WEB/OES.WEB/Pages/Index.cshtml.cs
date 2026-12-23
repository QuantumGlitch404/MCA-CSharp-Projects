using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OES.WEB.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet(string? view = null)
        {
            if (User.Identity?.IsAuthenticated == true && !string.Equals(view, "public", StringComparison.OrdinalIgnoreCase))
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToPage("/Admin/Index");
                }
                return RedirectToPage("/Student/Dashboard");
            }

            return Page();
        }
    }
}
