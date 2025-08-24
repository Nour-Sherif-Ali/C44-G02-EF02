using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF02.Model
{
    internal class Course_Inst
    {
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }

        public int? evaluate { get; set; }

        
        public Instructor Instructor { get; set; }
        public Course Course { get; set; }
    }
}
