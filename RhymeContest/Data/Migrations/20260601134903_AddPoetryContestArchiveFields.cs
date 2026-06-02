using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhymeContest.Migrations
{
    /// <inheritdoc />
    public partial class AddPoetryContestArchiveFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContestReviews_PoetryContests_PoetryContestId",
                table: "ContestReviews");

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAtUtc",
                table: "PoetryContests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "PoetryContests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_ContestReviews_PoetryContests_PoetryContestId",
                table: "ContestReviews",
                column: "PoetryContestId",
                principalTable: "PoetryContests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContestReviews_PoetryContests_PoetryContestId",
                table: "ContestReviews");

            migrationBuilder.DropColumn(
                name: "ArchivedAtUtc",
                table: "PoetryContests");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "PoetryContests");

            migrationBuilder.AddForeignKey(
                name: "FK_ContestReviews_PoetryContests_PoetryContestId",
                table: "ContestReviews",
                column: "PoetryContestId",
                principalTable: "PoetryContests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
