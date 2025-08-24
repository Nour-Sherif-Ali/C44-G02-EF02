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
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasIndex(n => n.Name).IsUnique();
            builder.Property(c => c.Duration)
                .IsRequired();

            builder.ToTable("Courses", t =>
            {
                t.HasCheckConstraint("CK_Course_Duration", "[Duration] > 0");
            });
        }
    }
}
