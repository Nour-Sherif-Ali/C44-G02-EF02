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
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            // Table name + check constraints
            builder.ToTable("Instructors", t =>
            {
                t.HasCheckConstraint("CK_Instructor_Salary", "[Salary] > 0");
                t.HasCheckConstraint("CK_Instructor_HourRateBouns", "[HourRateBouns] >= 0");
            });

            // Primary key
            builder.HasKey(i => i.Id);

            // Name column
            builder.Property(i => i.Name)
                   .IsRequired()
                   .HasColumnType("nvarchar(100)");

            // Salary column
            builder.Property(i => i.Salary)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            // Address column
            builder.Property(i => i.Address)
                   .HasColumnType("nvarchar(150)");

            // HourRateBouns column with default 0
            builder.Property(i => i.HourRateBouns)
                   .HasColumnType("decimal(10,2)")
                   .HasDefaultValue(0);

            // Foreign key → Department
            builder.HasOne(i => i.Department)
                   .WithMany(d => d.Instructors)
                   .HasForeignKey(i => i.Dept_ID)
                   .IsRequired();
        }
    }
}
