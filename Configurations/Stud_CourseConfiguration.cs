using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C44_G02_EF02.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C44_G02_EF02.Configurations
{
    internal class Stud_CourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {

            builder.ToTable("Stud_Course");

            builder.HasKey(sc => new { sc.Stud_ID, sc.Course_ID });

            builder.HasOne(sc => sc.Student)
                   .WithMany(s => s.Stud_Courses)
                   .HasForeignKey(sc => sc.Stud_ID)
                   .IsRequired();

            builder.HasOne(sc => sc.Course)
                   .WithMany(c => c.Stud_Courses)
                   .HasForeignKey(sc => sc.Course_ID)
                   .IsRequired();

            builder.Property(sc => sc.Grade)
                   .HasColumnType("int");
        }
    }
}
