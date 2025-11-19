using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PotatoDistroHRM.Pages.Admin
{
    public class AdminHomeModel : PageModel
    {
        public string? UserFullName { get; set; }

        public void OnGet()
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
            if (string.IsNullOrEmpty(UserFullName))
            {
                RedirectToPage("/Login");
            }
        }
    }
}

