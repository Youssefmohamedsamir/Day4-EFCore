using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class Topic
    {
        public int Id { get; set; }

        public string? Name { get; set; }


        public ICollection<Course> TopicCourseNav { get; set; } = new HashSet<Course>();
    }
}
