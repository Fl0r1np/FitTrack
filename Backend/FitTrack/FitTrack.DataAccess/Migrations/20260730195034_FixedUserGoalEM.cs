using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixedUserGoalEM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AchivedAt",
                table: "UserGoals",
                newName: "AchievedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AchievedAt",
                table: "UserGoals",
                newName: "AchivedAt");
        }
    }
}
