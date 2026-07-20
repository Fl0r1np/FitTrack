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
    public class WorkoutPlanConfiguration : IEntityTypeConfiguration<WorkoutPlan>
    {
        public void Configure(EntityTypeBuilder<WorkoutPlan> builder)
        {

            // Table name
            builder.ToTable("WorkoutPlans");

            // Primary key
            builder.HasKey(wp => wp.Id);

            // Column constraints
            builder.Property(wp => wp.Id).ValueGeneratedOnAdd(); // Auto-incrementing primary key


            builder.Property(wp => wp.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(wp => wp.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(wp => wp.AuthorId)
                .IsRequired();

            builder.Property(wp => wp.Category)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(wp => wp.DifficultyLevel)
                .IsRequired();

            builder.Property(wp => wp.IsPublic)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(wp => wp.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()"); // Default to current date and time

            builder.Property(wp => wp.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(wp => wp.Author)
                .WithMany(u => u.CreatedWorkoutPlans)
                .HasForeignKey(wp => wp.AuthorId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasMany(wp => wp.WorkoutDays)
                .WithOne(wd => wd.WorkoutPlan)
                .HasForeignKey(wd => wd.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(wp => wp.UserWorkoutPlans)
                .WithOne(uwp => uwp.WorkoutPlan)
                .HasForeignKey(uwp => uwp.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(wp => wp.WorkoutSessions)
                .WithOne(ws => ws.RefferenceWorkoutPlan)
                .HasForeignKey(ws => ws.RefferenceWorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
