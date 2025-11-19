using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PotatoDistroHRM.Services;

namespace PotatoDistroHRM.Pages.Admin
{
    public class ManageLeaveModel : PageModel
    {
        public string? UserFullName { get; set; }

        public void OnGet()
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
        }
    }
}

