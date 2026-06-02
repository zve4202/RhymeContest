using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhymeContest.Migrations
{
    /// <inheritdoc />
    public partial class AddContestWorkModeration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ModeratedAtUtc",
                table: "ContestWorks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModeratedById",
                table: "ContestWorks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "ContestWorks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ContestWorks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ContestWorks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModeratedAtUtc",
                table: "ContestWorks");

            migrationBuilder.DropColumn(
                name: "ModeratedById",
                table: "ContestWorks");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "ContestWorks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ContestWorks");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ContestWorks");
        }
    }
}
