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
    public class WorkoutSessionConfiguration : IEntityTypeConfiguration<WorkoutSession>
    {
        public void Configure(EntityTypeBuilder<WorkoutSession> builder)
        {

            // Table name
            builder.ToTable("WorkoutSessions");

            // Primary key
            builder.HasKey(ws => ws.Id);

            // Column configurations

            builder.Property(ws => ws.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            builder.Property(ws => ws.UserId)
                .IsRequired();

            builder.Property(ws => ws.Day)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(ws => ws.RefferenceWorkoutPlanId)
                .IsRequired(false);

            builder.Property(ws => ws.StartedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(ws => ws.EndedAt)
                .IsRequired(false);

            builder.Property(ws => ws.CaloriesBurned)
                .IsRequired(false);

            builder.Property(ws => ws.OverallFeeling)
                .IsRequired()
                .HasConversion<string>();

            // Relationships
            builder.HasOne(ws => ws.User)
                .WithMany(u => u.WorkoutSessions)
                .HasForeignKey(ws => ws.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ws => ws.RefferenceWorkoutPlan)
                .WithMany(wp => wp.WorkoutSessions)
                .HasForeignKey(ws => ws.RefferenceWorkoutPlanId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(ws => ws.WorkoutSessionExercises)
                .WithOne(wse => wse.WorkoutSession)
                .HasForeignKey(wse => wse.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
