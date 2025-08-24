using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF02.Model
{
    internal class Topic
    {
        public int ID { get; set; }
        public string? Name { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
