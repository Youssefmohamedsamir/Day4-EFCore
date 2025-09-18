using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class Student
    {
        public int id { get; set; }

        public string? Name { get; set; }

        public int age { get; set; }

        public string? address { get; set; }



        public int DepartmentId { get; set; }
        public Department? DepartNav { get; set; }


        [InverseProperty(nameof(StudentCourses.StudentNav02))]
        public ICollection<StudentCourses> StusentCoursesNav { get; set; } = new HashSet<StudentCourses>();





    }
}
