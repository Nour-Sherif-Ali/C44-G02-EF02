using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C44_G02_EF02.Model;
using Microsoft.EntityFrameworkCore;

namespace C44_G02_EF02.Configurations
{
    internal class TopicConfiguration : IEntityTypeConfiguration<Topic>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Topic> builder)
        {
            

            
            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasColumnType("nvarchar(100)");

            
            builder.HasIndex(t => t.Name)
                   .IsUnique();
        }
    }
}
