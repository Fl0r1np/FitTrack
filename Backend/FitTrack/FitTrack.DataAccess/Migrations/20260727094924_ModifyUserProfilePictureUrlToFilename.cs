using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ModifyUserProfilePictureUrlToFilename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfilePictureUrl",
                table: "Users",
                newName: "ProfilePictureFilename");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfilePictureFilename",
                table: "Users",
                newName: "ProfilePictureUrl");
        }
    }
}
