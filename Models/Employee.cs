namespace PotatoDistroHRM.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string BirthDate { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public char Gender { get; set; }
        public string Contact { get; set; } = string.Empty;
        public int? SuperiorId { get; set; }
        public string StartDate { get; set; } = string.Empty;
        public string? EndDate { get; set; }
        public double Salary { get; set; }
        public int DepartmentId { get; set; }
    }
}

