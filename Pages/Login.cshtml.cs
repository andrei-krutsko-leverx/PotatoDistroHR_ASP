using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PotatoDistroHRM.Services;

namespace PotatoDistroHRM.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IAuthenticationService _authService;

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Mode { get; set; } = "Employee";

        public string? ErrorMessage { get; set; }

        public LoginModel(IAuthenticationService authService)
        {
            _authService = authService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Invalid input";
                return Page();
            }

            var (success, userId, fullName) = await _authService.AuthenticateAsync(Id, Password, Mode);

            if (success)
            {
                HttpContext.Session.SetInt32("UserID", userId);
                HttpContext.Session.SetString("UserFullName", fullName);
                HttpContext.Session.SetString("Tab", "home");
                HttpContext.Session.SetString("Mode", Mode);

                if (Mode == "Employee")
                {
                    return RedirectToPage("/Employee/EmployeeHome");
                }
                else if (Mode == "Admin")
                {
                    return RedirectToPage("/Admin/AdminHome");
                }
            }

            ErrorMessage = "Invalid ID or password";
            return Page();
        }
    }
}

