using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    internal class Instructor
    {
        public int Id { get; set; }

        public int Name { get; set; }

        public int bouns { get; set; }

        public string? address { get; set; }

        public decimal Salary { get; set; }

        public int hour_rate { get; set; }




        public int DepartmentId { get; set; }
        public Department? DepartNav { get; set; }




        public int InstructorId { get; set; }
        public Instructor Instructornav { get; set; }



    }
}
