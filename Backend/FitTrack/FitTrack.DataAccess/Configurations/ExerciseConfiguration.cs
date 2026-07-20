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
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {

            // Table name
            builder.ToTable("Exercises");

            // Primary key
            builder.HasKey(e => e.Id);

            // Column configurations

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            builder.Property(e => e.AuthorId)
                .IsRequired(false);

            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(e => e.TargetMuscleGroup)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(e => e.DifficultyLevel)
                .IsRequired();

            builder.Property(e => e.ImageUrl)
                .IsRequired(false)
                .HasMaxLength(255);

            builder.Property(e => e.VideoUrl)
                .IsRequired(false)
                .HasMaxLength(255);

            builder.Property(e => e.IsPublic)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(e => e.Author)
                .WithMany(u => u.CreatedExercises)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.WorkoutDays)
                .WithOne(we => we.Exercise)
                .HasForeignKey(we => we.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.WorkoutSessionExercises)
                .WithOne(wse => wse.Exercise)
                .HasForeignKey(wse => wse.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);

        }

    }
}
