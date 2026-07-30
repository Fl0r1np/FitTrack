using FitTrack.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitTrack.Domain.Enums;

namespace FitTrack.DataAccess.Configurations
{
    public class UserGoalConfiguration : IEntityTypeConfiguration<UserGoalEM>
    {
        public void Configure(EntityTypeBuilder<UserGoalEM> builder)
        {
            
            // Table name
            builder.ToTable("UserGoals");

            // Column configurations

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

            builder.Property(ug => ug.AchievedAt)
                .IsRequired(false);

            builder.Property(ug => ug.Notes)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(ug => ug.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasDefaultValue(UserGoalStatus.Active);

            // Relationships

            builder.HasOne(ug => ug.User)
                .WithMany(u => u.UserGoals)
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
