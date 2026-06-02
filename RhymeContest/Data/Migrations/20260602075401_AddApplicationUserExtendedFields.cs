using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhymeContest.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationUserExtendedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "AppUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalSiteId",
                table: "AppUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsContestModerator",
                table: "AppUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegacyActive",
                table: "AppUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LegacyPersonId",
                table: "AppUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NickName",
                table: "AppUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationsEnabled",
                table: "AppUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "ExternalSiteId",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "IsContestModerator",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "IsLegacyActive",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "LegacyPersonId",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "NickName",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "NotificationsEnabled",
                table: "AppUsers");
        }
    }
}
