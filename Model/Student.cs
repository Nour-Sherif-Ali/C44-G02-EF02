using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF02.Model
{
    internal class Student
    {
        public int ID { get; set; }
        [Required]
        [Column ("Student First Name", TypeName ="nvarchar(50)" )]
        public string? FName { get; set; }

        [Required]
        [Column("Student Last Name", TypeName = "nvarchar(50)")]
        public string? LName { get; set; }

        [Column("Address" ,TypeName = "nvarchar(150)")]
        public string? Address { get; set; }

        [Required]
        [Range(18,60)]
        public int Age { get; set; }

        public int Dep_Id { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; }

    }
}
