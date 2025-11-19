using PotatoDistroHRM.Models;
using Microsoft.EntityFrameworkCore;

namespace PotatoDistroHRM.Data
{
    public class PotatoDbContext : DbContext
    {
        public PotatoDbContext(DbContextOptions<PotatoDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountAdmin> AccountAdmins { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee table
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirstName).HasColumnName("fname");
                entity.Property(e => e.LastName).HasColumnName("lname");
                entity.Property(e => e.BirthDate).HasColumnName("birthdate");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.Gender).HasColumnName("gender");
                entity.Property(e => e.Contact).HasColumnName("contact");
                entity.Property(e => e.SuperiorId).HasColumnName("superId");
                entity.Property(e => e.StartDate).HasColumnName("startDate");
                entity.Property(e => e.EndDate).HasColumnName("endDate");
                entity.Property(e => e.Salary).HasColumnName("salary");
                entity.Property(e => e.DepartmentId).HasColumnName("department");
            });

            // Configure Department table
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("department");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Hotline).HasColumnName("hotline");
                entity.Property(e => e.ManagerId).HasColumnName("manager");
            });

            // Configure Account table
            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("account");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Password).HasColumnName("password");
            });

            // Configure AccountAdmin table
            modelBuilder.Entity<AccountAdmin>(entity =>
            {
                entity.ToTable("account_admin");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Password).HasColumnName("password");
            });

            // Configure Leave table
            modelBuilder.Entity<Leave>(entity =>
            {
                entity.ToTable("leave");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");
                entity.Property(e => e.StartDate).HasColumnName("startDate");
                entity.Property(e => e.EndDate).HasColumnName("endDate");
                entity.Property(e => e.Reason).HasColumnName("reason");
                entity.Property(e => e.Status).HasColumnName("status");
            });

            // Configure Payroll table
            modelBuilder.Entity<Payroll>(entity =>
            {
                entity.ToTable("payroll");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");
                entity.Property(e => e.BaseSalary).HasColumnName("baseSalary");
                entity.Property(e => e.Bonus).HasColumnName("bonus");
                entity.Property(e => e.Deductions).HasColumnName("deductions");
                entity.Property(e => e.Month).HasColumnName("month");
                entity.Property(e => e.Year).HasColumnName("year");
            });
        }
    }
}

