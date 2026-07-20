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
    public class WorkoutSessionExercisesConfiguration : IEntityTypeConfiguration<WorkoutSessionExercises>
    {
        public void Configure(EntityTypeBuilder<WorkoutSessionExercises> builder)
        {

            // Table name
            builder.ToTable("WorkoutSessionExercises");

            // Primary key
            builder.HasKey(wse => new { wse.Id, wse.WorkoutSessionId, wse.ExerciseId });

            // Column configurations
            builder.Property(wse => wse.Id)
                .ValueGeneratedOnAdd();

            builder.Property(wse => wse.Sets)
                .IsRequired();

            builder.Property(wse => wse.SetOrder)
                .IsRequired();

            builder.Property(wse => wse.Reps)
                .IsRequired();

            builder.Property(wse => wse.WeightKg)
                .IsRequired();

            builder.Property(wse => wse.DurationSeconds)
                .IsRequired();

            builder.Property(wse => wse.RestSeconds)
                .IsRequired();

            builder.Property(wse => wse.Rpe)
                .IsRequired(false);

            builder.Property(wse => wse.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(wse => wse.CompletedAt)
                .IsRequired(false);

            // Relationships
            builder.HasOne(wse => wse.WorkoutSession)
                .WithMany(ws => ws.WorkoutSessionExercises)
                .HasForeignKey(wse => wse.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(wse => wse.Exercise)
                .WithMany(e => e.WorkoutSessionExercises)
                .HasForeignKey(wse => wse.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
