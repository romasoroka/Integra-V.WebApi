using Integra_V.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using React.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Infrastructure.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Description)
                   .IsRequired()
                   .HasMaxLength(1000);
            builder.Property(u => u.ReviewImage)
                  .IsRequired()
                  .HasMaxLength(100);
        }
    }
}
