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
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.ToTable("Course_Inst", t =>
            {
                
                t.HasCheckConstraint("CK_Course_Inst_Evaluate", "[Evaluate] BETWEEN 1 AND 10");
            });
            
            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.Course_Insts)   
                   .HasForeignKey(ci => ci.inst_ID)
                   .IsRequired();

            
            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.Course_Insts)   
                   .HasForeignKey(ci => ci.Course_ID)
                   .IsRequired();

            
            builder.Property(ci => ci.evaluate)
                   .HasColumnType("int");

            // Composite PK
            builder.HasKey(ci => new { ci.inst_ID, ci.Course_ID });

            // FK → Instructor
            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.Course_Insts)
                   .HasForeignKey(ci => ci.inst_ID);

            // FK → Course
            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.Course_Insts)
                   .HasForeignKey(ci => ci.Course_ID);

            // Check constraint
            builder.ToTable(t =>
                t.HasCheckConstraint("CK_CourseInst_Evaluate", "[evaluate] BETWEEN 1 AND 10")
                );
        }
    }
}
