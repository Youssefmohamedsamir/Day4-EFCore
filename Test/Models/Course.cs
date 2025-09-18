using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class Course
    {
        public int id { get; set; }

        public string? Name { get; set; }

        public string? Duration { get; set; }

        public string? Description { get; set; }




        public ICollection<StudentCourses> StCourseNav03 { get; set; } = new HashSet<StudentCourses>();



        public int TopicId { get; set; }
        public Topic? TopicNav { get; set; }

    }
}
