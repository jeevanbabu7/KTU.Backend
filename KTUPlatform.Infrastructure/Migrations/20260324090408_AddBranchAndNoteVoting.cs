using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KTUPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchAndNoteVoting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "NoteId",
                table: "Votes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Branch",
                table: "Subjects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpvoteCount",
                table: "Notes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Votes_NoteId",
                table: "Votes",
                column: "NoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_Notes_NoteId",
                table: "Votes",
                column: "NoteId",
                principalTable: "Notes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Votes_Notes_NoteId",
                table: "Votes");

            migrationBuilder.DropIndex(
                name: "IX_Votes_NoteId",
                table: "Votes");

            migrationBuilder.DropColumn(
                name: "NoteId",
                table: "Votes");

            migrationBuilder.DropColumn(
                name: "Branch",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "UpvoteCount",
                table: "Notes");
        }
    }
}
