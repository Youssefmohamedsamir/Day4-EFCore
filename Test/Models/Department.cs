using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class Department
    {
        public int Id { get; set; }

        public string? Name { get; set; }




        public ICollection<Student> StudentNav { get; set; } = new HashSet<Student>();



        public int InstructorId { get; set; }
        public ICollection<Instructor> InstructorNav02 { get; set; } = new HashSet<Instructor>();

    }
}
