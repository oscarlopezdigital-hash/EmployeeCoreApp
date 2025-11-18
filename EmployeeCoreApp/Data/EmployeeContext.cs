using EmployeeCoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCoreApp.Data
{
    public class EmployeeContext: DbContext
    {
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;

        public EmployeeContext(DbContextOptions<EmployeeContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                
                new Department { DepartmentID = 1, DepartmentName = "HR" },
                new Department { DepartmentID = 2, DepartmentName = "IT" },
                new Department { DepartmentID = 3, DepartmentName = "Finance" },
                new Department { DepartmentID = 4, DepartmentName = "Marketing" }
            );
        }
    }
}
