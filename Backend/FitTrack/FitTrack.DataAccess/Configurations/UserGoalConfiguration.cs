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
    public class UserGoalConfiguration : IEntityTypeConfiguration<UserGoal>
    {
        public void Configure(EntityTypeBuilder<UserGoal> builder)
        {
            
            // Table name
            builder.ToTable("UserGoals");

            // Primary key
            builder.HasKey(ug => ug.Id);

            // Column configurations

            builder.Property(ug => ug.Id)
                .ValueGeneratedOnAdd();

            builder.Property(ug => ug.UserId)
                .IsRequired();

            builder.Property(ug => ug.GoalType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(ug => ug.TargetWeightKg)
                .IsRequired();

            builder.Property(ug => ug.SetAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(ug => ug.TargetDate)
                .IsRequired();

            builder.Property(ug => ug.AchivedAt)
                .IsRequired(false);

            builder.Property(ug => ug.Notes)
                .IsRequired(false)
                .HasMaxLength(500);

            // Relationships

            builder.HasOne(ug => ug.User)
                .WithMany(u => u.UserGoals)
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
