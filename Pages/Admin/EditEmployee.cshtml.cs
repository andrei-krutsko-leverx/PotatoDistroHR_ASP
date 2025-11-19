using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PotatoDistroHRM.Services;

namespace PotatoDistroHRM.Pages.Admin
{
    public class EditEmployeeModel : PageModel
    {
        private readonly IEmployeeService _employeeService;

        [BindProperty]
        public Models.Employee Employee { get; set; } = new();

        public string? UserFullName { get; set; }
        public string? ErrorMessage { get; set; }

        public EditEmployeeModel(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
            if (string.IsNullOrEmpty(UserFullName))
            {
                return RedirectToPage("/Login");
            }

            Employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (Employee == null)
            {
                ErrorMessage = "Employee not found";
                return RedirectToPage("EmployeeList");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fill in all required fields";
                return Page();
            }

            var result = await _employeeService.UpdateEmployeeAsync(Employee);
            if (result)
            {
                return RedirectToPage("EmployeeList");
            }

            ErrorMessage = "Error updating employee";
            return Page();
        }
    }
}
