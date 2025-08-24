using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace C44_G02_EF02.Model
{
    internal class Department
    {
        public int ID { get; set; }
        [Required]
        [Column("Department Name", TypeName = "nvarchar(100)")]
        public string? Name { get; set; }

        public int? Ins_ID { get; set; }

        [ForeignKey(nameof(Ins_ID))]
        public Instructor? DepartmentHead { get; set; }

        
        [Required]
        [Column(TypeName = "date")]
        public DateTime HiringDate { get; set; }
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

    }
}
