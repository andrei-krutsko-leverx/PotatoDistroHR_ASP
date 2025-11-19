using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PotatoDistroHRM.Pages.Employee
{
    public class EmployeeHomeModel : PageModel
    {
        public string? UserFullName { get; set; }

        public void OnGet()
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
        }
    }
}

