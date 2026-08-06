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
    public class UserConfiguration : IEntityTypeConfiguration<UserEM>
    {
        public void Configure(EntityTypeBuilder<UserEM> builder)
        {

            // Table name
            builder.ToTable("Users");

            // Column configurations

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.BirthDay)
                .IsRequired();

            builder.Property(u => u.Gender)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(u => u.WeightKg)
                .IsRequired();

            builder.Property(u => u.ProfilePictureFilename)
                .IsRequired(false)
                .HasMaxLength(255);

            builder.Property(u => u.FitnessLevel)
                .IsRequired()
                .HasConversion<string>();

            // Relationships

            builder.HasMany(u => u.CreatedExercises)
                .WithOne(e => e.Author)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.CreatedWorkoutPlans)
                .WithOne(wp => wp.Author)
                .HasForeignKey(wp => wp.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.WorkoutPlans)
                .WithOne(uwp => uwp.User)
                .HasForeignKey(uwp => uwp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.WorkoutSessions)
                .WithOne(ws => ws.User)
                .HasForeignKey(ws => ws.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.BodyWeights)
                .WithOne(ubw => ubw.User)
                .HasForeignKey(ubw => ubw.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.UserGoals)
                .WithOne(ug => ug.User)
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.CalorieLogs)
                .WithOne(cl => cl.User)
                .HasForeignKey(cl => cl.UserId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
