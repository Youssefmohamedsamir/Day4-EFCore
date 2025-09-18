using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace Test.Base
{
    internal class DataContext:DbContext
    {


        public DataContext () : base () { }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=ITI0Test;Trusted_Connection=true;TrustServerCertificate = true");

            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                 .HasOne(S => S.DepartNav)
                 .WithMany(D => D.StudentNav)
                 .HasForeignKey(D => D.id);

            modelBuilder.Entity<Student>()
                .HasMany(stc => stc.StusentCoursesNav)
                .WithOne(s => s.StudentNav02)
                .HasForeignKey(s => s.StudentId);

            modelBuilder.Entity<StudentCourses>()
                .HasOne(St => St.CourseNav02)
                .WithMany(C => C.StCourseNav03)
                .HasForeignKey(st => st.CourseId);

            modelBuilder.Entity<Course>()
                .HasOne(T => T.TopicNav)
                .WithMany(T => T.TopicCourseNav)
                .HasForeignKey(T => T.id);


            modelBuilder.Entity<Instructor>()
                .HasOne(I => I.DepartNav)
                .WithMany(D => D.InstructorNav02)
                .HasForeignKey(I => I.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Instructor>()
                .HasOne(I => I.Instructornav)
                )
                


        }






    }
}
