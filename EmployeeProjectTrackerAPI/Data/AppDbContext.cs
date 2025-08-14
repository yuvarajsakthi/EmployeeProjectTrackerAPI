using EmployeeProjectTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectTrackerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                .HasMany(e => e.Employees)
                .WithOne(p => p.Project)
                .HasForeignKey(p => p.ProjectId);

            modelBuilder.Entity<Project>()
                .Property(p => p.Budget)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.ProjectCode)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeCode)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Project>().HasData(
                new Project { ProjectId = 1, ProjectCode = "PRJ001", ProjectName = "Hotel Booking System", StartDate = new DateTime(2025, 1, 10), EndDate = null, Budget = 1500000 },
                new Project { ProjectId = 2, ProjectCode = "PRJ002", ProjectName = "Flight Management", StartDate = new DateTime(2025, 2, 1), EndDate = null, Budget = 2000000 },
                new Project { ProjectId = 3, ProjectCode = "PRJ003", ProjectName = "Loan Management System", StartDate = new DateTime(2025, 3, 5), EndDate = null, Budget = 1800000 },
                new Project { ProjectId = 4, ProjectCode = "PRJ004", ProjectName = "Mobile Banking App", StartDate = new DateTime(2025, 4, 12), EndDate = null, Budget = 1000000 },
                new Project { ProjectId = 5, ProjectCode = "PRJ005", ProjectName = "E-Commerce Platform", StartDate = new DateTime(2025, 5, 20), EndDate = null, Budget = 1200000 }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, EmployeeCode = "EMP001", FullName = "Kiran", Email = "kiran@kanini.com", Designation = "Software Engineer", Salary = 75000, ProjectId = 1 },
                new Employee { EmployeeId = 2, EmployeeCode = "EMP002", FullName = "Jack", Email = "jack@kanini.com", Designation = "UI/UX Designer", Salary = 65000, ProjectId = 1 },
                new Employee { EmployeeId = 3, EmployeeCode = "EMP003", FullName = "Yuvaraj S", Email = "yuvaraj@kanini.com", Designation = "Backend Developer", Salary = 80000, ProjectId = 2 },
                new Employee { EmployeeId = 4, EmployeeCode = "EMP004", FullName = "Goutham", Email = "goutham@kanini.com", Designation = "Project Manager", Salary = 95000, ProjectId = 3 },
                new Employee { EmployeeId = 5, EmployeeCode = "EMP005", FullName = "Vinay", Email = "vinay@kanini.com", Designation = "QA Engineer", Salary = 60000, ProjectId = 4 }
            );
        }
    }
}
