using FitTrack.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitTrack.DataAccess.Configurations
{
    public class UserCalorieLogConfiguration : IEntityTypeConfiguration<UserCalorieLogEM>
    {
        public void Configure(EntityTypeBuilder<UserCalorieLogEM> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();

            builder.Property(c => c.CaloriesKcal)
                .IsRequired();

            builder.Property(c => c.LoggedAt)
                .IsRequired();

            builder.Property(c => c.Notes)
                .HasMaxLength(500);

            builder.HasOne(c => c.User)
                .WithMany(u => u.CalorieLogs)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
