using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF02.Model
{
    internal class Stud_Course
    {
        public int Stud_ID { get; set; }
        public Student Student { get; set; } = null!;

        public int Course_ID { get; set; }
        public Course Course { get; set; } = null!;

        public int? Grade { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
      
    }
}

