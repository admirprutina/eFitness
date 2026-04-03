using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFitness.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMembershipIdToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Drop foreign key constraint
            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Memberships_MembershipId",
                table: "Subscriptions");

            // Step 2: Drop all subscriptions (data will be lost - this is a breaking change)
            migrationBuilder.Sql("DELETE FROM Subscriptions");

            // Step 3: Drop and recreate Memberships table
            migrationBuilder.DropTable(name: "Memberships");

            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    MembershipId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DiscountId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    StripePriceId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.MembershipId);
                    table.ForeignKey(
                        name: "FK_Memberships_Discounts_DiscountId",
                        column: x => x.DiscountId,
                        principalTable: "Discounts",
                        principalColumn: "DiscountId");
                });

            // Step 4: Alter Subscriptions.MembershipId to string
            migrationBuilder.AlterColumn<string>(
                name: "MembershipId",
                table: "Subscriptions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            // Step 5: Recreate foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Memberships_MembershipId",
                table: "Subscriptions",
                column: "MembershipId",
                principalTable: "Memberships",
                principalColumn: "MembershipId",
                onDelete: ReferentialAction.Cascade);

            // Step 6: Recreate index
            migrationBuilder.CreateIndex(
                name: "IX_Memberships_DiscountId",
                table: "Memberships",
                column: "DiscountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Step 1: Drop foreign key
            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Memberships_MembershipId",
                table: "Subscriptions");

            // Step 2: Drop all subscriptions
            migrationBuilder.Sql("DELETE FROM Subscriptions");

            // Step 3: Drop and recreate Memberships table with int ID
            migrationBuilder.DropTable(name: "Memberships");

            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    MembershipId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiscountId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.MembershipId);
                    table.ForeignKey(
                        name: "FK_Memberships_Discounts_DiscountId",
                        column: x => x.DiscountId,
                        principalTable: "Discounts",
                        principalColumn: "DiscountId");
                });

            // Step 4: Alter Subscriptions.MembershipId back to int
            migrationBuilder.AlterColumn<int>(
                name: "MembershipId",
                table: "Subscriptions",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            // Step 5: Recreate foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Memberships_MembershipId",
                table: "Subscriptions",
                column: "MembershipId",
                principalTable: "Memberships",
                principalColumn: "MembershipId",
                onDelete: ReferentialAction.Cascade);

            // Step 6: Recreate index
            migrationBuilder.CreateIndex(
                name: "IX_Memberships_DiscountId",
                table: "Memberships",
                column: "DiscountId");
        }
    }
}
