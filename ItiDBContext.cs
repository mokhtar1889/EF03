using EF03.Views;
using EFCoreAssignment.Configurations;
using EFCoreAssignment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment
{
    internal class ItiDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=. ; Database=ItiEFCore ; Trusted_Connection=true ; TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<StudentDepartment>().HasNoKey().ToView("StudentsDepartment");
            
        }
         
        public DbSet<Student> Students { get; set; } 
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<CourseInstructor> CoursesInstructors { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructors> instructors { get; set; }

        //StudentDepartment view
        public DbSet<StudentDepartment> StudentDepartments { get; set; }

    }
}
