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
    public class WorkoutDayExercisesConfiguration : IEntityTypeConfiguration<WorkoutDayExercisesEM>
    {
        public void Configure(EntityTypeBuilder<WorkoutDayExercisesEM> builder)
        {

            // Table name
            builder.ToTable("WorkoutDayExercises");

         
            // Column configurations

            builder.Property(wde => wde.Sets)
                .IsRequired();

            builder.Property(wde => wde.SetOrder)
                .IsRequired();

            builder.Property(wde => wde.Reps)
                .IsRequired();

            // Relationships
            builder.HasOne(wde => wde.WorkoutDay)
                .WithMany(wd => wd.WorkoutExercises)
                .HasForeignKey(wde => wde.WorkoutDayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(wde => wde.Exercise)
                .WithMany(e => e.WorkoutDays)
                .HasForeignKey(wde => wde.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);



        }
    }
}
