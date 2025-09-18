using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class CourseInstructor
    {
        public string? Evalution { get; set; }


        public ICollection<Instructor> CourseInstructorNav { get; set; } = new HashSet<Instructor>();




    }
}
