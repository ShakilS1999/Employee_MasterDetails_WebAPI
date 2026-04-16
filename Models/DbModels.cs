using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace EmployeeMasterDetails.Server.Models
{
    [Table(nameof(Employee))]
    public class Employee
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeID { get; set; }

        [Required]
        public string EmployeeName { get; set; }

        [Required]
        public string EmployeeCode { get; set; }

        public string Position { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required]
        public int Age { get; set; }

        
        [Required]
        public DateTime JoiningDate { get; set; } 

        public string? ImagePath { get; set; }    

        [Required]
        public bool IsPermanent { get; set; }     
        

        [ForeignKey(nameof(Department.DepartmentID))]
        public int DepartmentID { get; set; }

        [JsonIgnore]
        public Department? Department { get; set; }
    }

    [Table(nameof(Department))]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepartmentID { get; set; }

        [Required, NotNull]
        public string DepartmentName { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }

    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; } = default!;
        public DbSet<Employee> Employees { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seeding Data
            modelBuilder.Entity<Department>().HasData(new Department[]
            {
                new Department { DepartmentID = 1, DepartmentName = "IT" },
                new Department { DepartmentID = 2, DepartmentName = "HR" },
                new Department { DepartmentID = 3, DepartmentName = "Accounts" }
            });

            modelBuilder.Entity<Employee>().HasData(new Employee[]
            {
                new Employee {
                    EmployeeID = 1,
                    EmployeeName = "John Doe",
                    EmployeeCode = "EMP-001",
                    Position = "Developer",
                    Salary = 5000,
                    Age = 30,
                    JoiningDate = new DateTime(2023, 01, 10), 
                    IsPermanent = true,                      
                    DepartmentID = 1
                },
                new Employee {
                    EmployeeID = 2,
                    EmployeeName = "Jane Smith",
                    EmployeeCode = "EMP-002",
                    Position = "Manager",
                    Salary = 8000,
                    Age = 40,
                    JoiningDate = new DateTime(2022, 05, 20), 
                    IsPermanent = true,                      
                    DepartmentID = 2
                }
            });
        }
    }
}