using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFitness.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddShopProductCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateTable(
                name: "ShopProductCategories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopProductCategories", x => x.CategoryId);
                });

          
            migrationBuilder.InsertData(
                table: "ShopProductCategories",
                columns: new[] { "CategoryId", "Name", "Description", "IsActive" },
                values: new object[] { 1, "Supplements", "Default category for existing products", true }
            );

          
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "ShopProducts",
                type: "int",
                nullable: false,
                defaultValue: 1);

           
            migrationBuilder.CreateIndex(
                name: "IX_ShopProducts_CategoryId",
                table: "ShopProducts",
                column: "CategoryId");

            
            migrationBuilder.AddForeignKey(
                name: "FK_ShopProducts_ShopProductCategories_CategoryId",
                table: "ShopProducts",
                column: "CategoryId",
                principalTable: "ShopProductCategories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopProducts_ShopProductCategories_CategoryId",
                table: "ShopProducts");

            migrationBuilder.DropIndex(
                name: "IX_ShopProducts_CategoryId",
                table: "ShopProducts");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ShopProducts");

            migrationBuilder.DropTable(
                name: "ShopProductCategories");
        }

    }
}
