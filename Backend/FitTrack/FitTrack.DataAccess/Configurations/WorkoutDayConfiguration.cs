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
    public class WorkoutDayConfiguration : IEntityTypeConfiguration<WorkoutDay>
    {
        public void Configure(EntityTypeBuilder<WorkoutDay> builder)
        {

            // Table name
            builder.ToTable("WorkoutDays");

            // Primary key
            builder.HasKey(wd => wd.Id);

            // Column configurations
            builder.Property(wd => wd.Id)
                .ValueGeneratedOnAdd();

            builder.Property(wd => wd.WorkoutPlanId)
                .IsRequired();

            builder.Property(wd => wd.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(wd => wd.DayOfWeek)
                .IsRequired();

            // Relationships
            builder.HasOne(wd => wd.WorkoutPlan)
                .WithMany(wp => wp.WorkoutDays)
                .HasForeignKey(wd => wd.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(wd => wd.WorkoutExercises)
                .WithOne(we => we.WorkoutDay)
                .HasForeignKey(we => we.WorkoutDayId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
