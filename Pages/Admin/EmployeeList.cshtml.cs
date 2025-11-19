using Microsoft.AspNetCore.Mvc.RazorPages;
using PotatoDistroHRM.Services;
using PotatoDistroHRM.Models;

namespace PotatoDistroHRM.Pages.Admin
{
    public class EmployeeListModel : PageModel
    {
        private readonly IEmployeeService _employeeService;
        public List<Models.Employee> Employees { get; set; } = new();
        public string? UserFullName { get; set; }

        public EmployeeListModel(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task OnGetAsync()
        {
            UserFullName = HttpContext.Session.GetString("UserFullName");
            if (string.IsNullOrEmpty(UserFullName))
            {
                RedirectToPage("/Login");
                return;
            }
            Employees = await _employeeService.GetAllEmployeesAsync();
        }
    }
}
