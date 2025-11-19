using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PotatoDistroHRM.Services;
using PotatoDistroHRM.Models;

namespace PotatoDistroHRM.Pages.Admin
{
    public class AddEmployeeModel : PageModel
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;

        [BindProperty]
        public Models.Employee Employee { get; set; } = new();

        public string? UserFullName { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public AddEmployeeModel(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        public void OnGet()
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
            if (string.IsNullOrEmpty(UserFullName))
            {
                RedirectToPage("/Login");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fill in all required fields";
                return Page();
            }

            var result = await _employeeService.AddEmployeeAsync(Employee);
            if (result)
            {
                SuccessMessage = "Employee added successfully!";
                return RedirectToPage("EmployeeList");
            }

            ErrorMessage = "Error adding employee. Please try again.";
            return Page();
        }
    }
}
