using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
namespace assignment.Model
{
    internal class ITIDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server= .;Database= ITI; Trusted_Connection= true; TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfiguration());
            ///===================================================
           //modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        DbSet<Student> Students { get; set; }

        DbSet<Department> Departments { get; set; }
        DbSet<Instructor> Instructors { get; set; }

        DbSet<Course> Courses { get; set; }

        DbSet<Topic> Topics { get; set; }
        DbSet<Stud_Course> Stud_Courses { get; set; }

        DbSet<Course_Inst> Instructor_Courses { get; set; }
    }

}
