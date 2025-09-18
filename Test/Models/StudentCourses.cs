using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class StudentCourses
    {
        public int Grade { get; set; }



        public int StudentId { get; set; }

        public Student? StudentNav02 { get; set; }



        public int CourseId { get; set; }
        public Course? CourseNav02 { get; set; }



    }
}
