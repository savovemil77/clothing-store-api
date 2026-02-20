using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothingStore.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddProductFieldsAndStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "Uncategorized");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Products",
                type: "TEXT",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Products",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Category", table: "Products");
            migrationBuilder.DropColumn(name: "Description", table: "Products");
            migrationBuilder.DropColumn(name: "StockQuantity", table: "Products");
        }
    }
}
