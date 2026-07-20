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
    public class UserWorkoutPlansConfiguration : IEntityTypeConfiguration<UserWorkoutPlansEM>
    {
        public void Configure(EntityTypeBuilder<UserWorkoutPlansEM> builder)
        {
            
            // Table name   
            builder.ToTable("UserWorkoutPlans");

            // Primary key
            builder.HasKey(uwp => new { uwp.UserId, uwp.WorkoutPlanId }); // Composite primary key

            // Column configurations

            builder.Property(uwp => uwp.IsSelected)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(uwp => uwp.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships

            builder.HasOne(uwp => uwp.User)
                .WithMany(u => u.WorkoutPlans)
                .HasForeignKey(uwp => uwp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(uwp => uwp.WorkoutPlan)
                .WithMany(wp => wp.UserWorkoutPlans)
                .HasForeignKey(uwp => uwp.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
