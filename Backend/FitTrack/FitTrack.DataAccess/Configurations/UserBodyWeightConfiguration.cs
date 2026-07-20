using FitTrack.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Configurations
{
    public class UserBodyWeightConfiguration : IEntityTypeConfiguration<UserBodyWeight>
    {
        public void Configure(EntityTypeBuilder<UserBodyWeight> builder)
        {

            // Table name
            builder.ToTable("UserBodyWeights");

            // Primary key
            builder.HasKey(ubw => ubw.Id);

            // Column configurations
            builder.Property(ubw => ubw.Id)
                .ValueGeneratedOnAdd();

            builder.Property(ubw => ubw.UserId)
                .IsRequired();

            builder.Property(ubw => ubw.WeightKg)
                .IsRequired();

            builder.Property(ubw => ubw.RecordedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(ubw => ubw.Notes)
                .IsRequired(false)
                .HasMaxLength(500);


            // Relationships
            builder.HasOne(ubw => ubw.User)
                .WithMany(u => u.BodyWeights)
                .HasForeignKey(ubw => ubw.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
