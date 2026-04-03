using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFitness.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndex_ChatThreadState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChatThreadStates_MemberId",
                table: "ChatThreadStates");

            migrationBuilder.CreateIndex(
                name: "IX_ChatThreadStates_MemberId_TrainerId",
                table: "ChatThreadStates",
                columns: new[] { "MemberId", "TrainerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChatThreadStates_MemberId_TrainerId",
                table: "ChatThreadStates");

            migrationBuilder.CreateIndex(
                name: "IX_ChatThreadStates_MemberId",
                table: "ChatThreadStates",
                column: "MemberId");
        }
    }
}
