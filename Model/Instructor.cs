using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF02.Model
{
    internal class Instructor
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public decimal Salary { get; set; }

        public string? Address { get; set; }

        public decimal HourRateBouns { get; set; } = 0;

        public int Dept_ID { get; set; }
        [Required]
        public Department Department { get; set; }
        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();

    }
}
