using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhymeContest.Migrations
{
    /// <inheritdoc />
    public partial class InitialContestFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Verses");

            migrationBuilder.DropTable(
                name: "Votes");

            migrationBuilder.DropTable(
                name: "BattleRounds");

            migrationBuilder.DropTable(
                name: "Battles");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ContestTopics",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ContestTopics",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AddColumn<int>(
                name: "PoetryContestId",
                table: "ContestTopics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PoetryContests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ModeratorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BeginAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubmissionEndsAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VotingBeginsAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VotingEndsAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaxWorksPerAuthor = table.Column<int>(type: "int", nullable: false),
                    RequireAuthorVoting = table.Column<bool>(type: "bit", nullable: false),
                    AllowOutOfCompetitionWorks = table.Column<bool>(type: "bit", nullable: false),
                    AllowModeratorVoting = table.Column<bool>(type: "bit", nullable: false),
                    MinVoteValue = table.Column<int>(type: "int", nullable: false),
                    MaxVoteValue = table.Column<int>(type: "int", nullable: false),
                    SpecialVoteValue = table.Column<int>(type: "int", nullable: false),
                    MaxSpecialVotesPerVoter = table.Column<int>(type: "int", nullable: false),
                    TotalVotesPerVoter = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetryContests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PoetryContests_AppUsers_ModeratorId",
                        column: x => x.ModeratorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContestVotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoetryContestId = table.Column<int>(type: "int", nullable: false),
                    VoterId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DelegatedByAuthorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestVotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestVotes_AppUsers_DelegatedByAuthorId",
                        column: x => x.DelegatedByAuthorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestVotes_AppUsers_VoterId",
                        column: x => x.VoterId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestVotes_PoetryContests_PoetryContestId",
                        column: x => x.PoetryContestId,
                        principalTable: "PoetryContests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestWorks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoetryContestId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    TopicLine = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAnonymous = table.Column<bool>(type: "bit", nullable: false),
                    IsOutOfCompetition = table.Column<bool>(type: "bit", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    IsNewWorkConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestWorks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestWorks_AppUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestWorks_PoetryContests_PoetryContestId",
                        column: x => x.PoetryContestId,
                        principalTable: "PoetryContests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestPublicationPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoetryContestId = table.Column<int>(type: "int", nullable: false),
                    ContestWorkId = table.Column<int>(type: "int", nullable: false),
                    PostNumber = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsOverflowPost = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestPublicationPosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestPublicationPosts_ContestWorks_ContestWorkId",
                        column: x => x.ContestWorkId,
                        principalTable: "ContestWorks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestPublicationPosts_PoetryContests_PoetryContestId",
                        column: x => x.PoetryContestId,
                        principalTable: "PoetryContests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoetryContestId = table.Column<int>(type: "int", nullable: false),
                    ContestWorkId = table.Column<int>(type: "int", nullable: true),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestReviews_AppUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestReviews_ContestWorks_ContestWorkId",
                        column: x => x.ContestWorkId,
                        principalTable: "ContestWorks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestReviews_PoetryContests_PoetryContestId",
                        column: x => x.PoetryContestId,
                        principalTable: "PoetryContests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContestVoteItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestVoteId = table.Column<int>(type: "int", nullable: false),
                    ContestWorkId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    IsMaskedSelfVote = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestVoteItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestVoteItems_ContestVotes_ContestVoteId",
                        column: x => x.ContestVoteId,
                        principalTable: "ContestVotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContestVoteItems_ContestWorks_ContestWorkId",
                        column: x => x.ContestWorkId,
                        principalTable: "ContestWorks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContestWorkImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestWorkId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestWorkImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestWorkImages_ContestWorks_ContestWorkId",
                        column: x => x.ContestWorkId,
                        principalTable: "ContestWorks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopics_PoetryContestId",
                table: "ContestTopics",
                column: "PoetryContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestPublicationPosts_ContestWorkId",
                table: "ContestPublicationPosts",
                column: "ContestWorkId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestPublicationPosts_PoetryContestId",
                table: "ContestPublicationPosts",
                column: "PoetryContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestReviews_AuthorId",
                table: "ContestReviews",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestReviews_ContestWorkId",
                table: "ContestReviews",
                column: "ContestWorkId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestReviews_PoetryContestId",
                table: "ContestReviews",
                column: "PoetryContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestVoteItems_ContestVoteId_ContestWorkId",
                table: "ContestVoteItems",
                columns: new[] { "ContestVoteId", "ContestWorkId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContestVoteItems_ContestWorkId",
                table: "ContestVoteItems",
                column: "ContestWorkId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestVotes_DelegatedByAuthorId",
                table: "ContestVotes",
                column: "DelegatedByAuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestVotes_PoetryContestId_VoterId",
                table: "ContestVotes",
                columns: new[] { "PoetryContestId", "VoterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContestVotes_VoterId",
                table: "ContestVotes",
                column: "VoterId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestWorkImages_ContestWorkId",
                table: "ContestWorkImages",
                column: "ContestWorkId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestWorks_AuthorId",
                table: "ContestWorks",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestWorks_PoetryContestId_Number",
                table: "ContestWorks",
                columns: new[] { "PoetryContestId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PoetryContests_ModeratorId",
                table: "PoetryContests",
                column: "ModeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContestTopics_PoetryContests_PoetryContestId",
                table: "ContestTopics",
                column: "PoetryContestId",
                principalTable: "PoetryContests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContestTopics_PoetryContests_PoetryContestId",
                table: "ContestTopics");

            migrationBuilder.DropTable(
                name: "ContestPublicationPosts");

            migrationBuilder.DropTable(
                name: "ContestReviews");

            migrationBuilder.DropTable(
                name: "ContestVoteItems");

            migrationBuilder.DropTable(
                name: "ContestWorkImages");

            migrationBuilder.DropTable(
                name: "ContestVotes");

            migrationBuilder.DropTable(
                name: "ContestWorks");

            migrationBuilder.DropTable(
                name: "PoetryContests");

            migrationBuilder.DropIndex(
                name: "IX_ContestTopics_PoetryContestId",
                table: "ContestTopics");

            migrationBuilder.DropColumn(
                name: "PoetryContestId",
                table: "ContestTopics");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ContestTopics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ContestTopics",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Battles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OpponentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WinnerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FinishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Battles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Battles_AppUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Battles_AppUsers_OpponentId",
                        column: x => x.OpponentId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Battles_AppUsers_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BattleRounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BattleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoundNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BattleRounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BattleRounds_Battles_BattleId",
                        column: x => x.BattleId,
                        principalTable: "Battles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BattleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AppUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_Battles_BattleId",
                        column: x => x.BattleId,
                        principalTable: "Battles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Votes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BattleId = table.Column<int>(type: "int", nullable: false),
                    VotedForUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VoterId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Votes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Votes_AppUsers_VotedForUserId",
                        column: x => x.VotedForUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Votes_AppUsers_VoterId",
                        column: x => x.VoterId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Votes_Battles_BattleId",
                        column: x => x.BattleId,
                        principalTable: "Battles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Verses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BattleRoundId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Verses_AppUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Verses_BattleRounds_BattleRoundId",
                        column: x => x.BattleRoundId,
                        principalTable: "BattleRounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BattleRounds_BattleId",
                table: "BattleRounds",
                column: "BattleId");

            migrationBuilder.CreateIndex(
                name: "IX_Battles_CreatorId",
                table: "Battles",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Battles_OpponentId",
                table: "Battles",
                column: "OpponentId");

            migrationBuilder.CreateIndex(
                name: "IX_Battles_WinnerId",
                table: "Battles",
                column: "WinnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorId",
                table: "Comments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_BattleId",
                table: "Comments",
                column: "BattleId");

            migrationBuilder.CreateIndex(
                name: "IX_Verses_AuthorId",
                table: "Verses",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Verses_BattleRoundId",
                table: "Verses",
                column: "BattleRoundId");

            migrationBuilder.CreateIndex(
                name: "IX_Votes_BattleId_VoterId",
                table: "Votes",
                columns: new[] { "BattleId", "VoterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Votes_VotedForUserId",
                table: "Votes",
                column: "VotedForUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Votes_VoterId",
                table: "Votes",
                column: "VoterId");
        }
    }
}
