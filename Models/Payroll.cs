namespace PotatoDistroHRM.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public double BaseSalary { get; set; }
        public double Bonus { get; set; }
        public double Deductions { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
}

