using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations
{
    public partial class all : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- CREATE TABLES ---
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 30, nullable: false),
                    DisplayOrder = table.Column<int>(nullable: false),
                    Photo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(nullable: false),
                    Author = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ISBN = table.Column<string>(nullable: true),
                    ListPrice = table.Column<double>(nullable: false),
                    Price = table.Column<double>(nullable: false),
                    Price50 = table.Column<double>(nullable: false),
                    Price100 = table.Column<double>(nullable: false),
                    Photo = table.Column<string>(nullable: true),
                    CategoryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // --- SEED CATEGORIES ---
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "DisplayOrder", "Photo" },
                values: new object[,]
                {
                    { 1, "History", 3, "https://example.com/h.jpg" },
                    { 2, "Phone", 4, "https://example.com/p.jpg" },
                    { 3, "Fantasy", 5, "https://example.com/f.jpg" }
                });

            // --- SEED 10 PRODUCTS ---
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[]
                {
                    "Id", "Title", "Author", "Description",
                    "ISBN", "ListPrice", "Price", "Price50",
                    "Price100", "Photo", "CategoryId"
                },
                values: new object[,]
                {
                    { 1, "Book A", "Author 1", "...", "111", 20.0, 18.0, 15.0, 10.0, "https://picsum.photos/id/101/300/300", 1 },
                    { 2, "Book B", "Author 2", "...", "222", 25.0, 23.0, 20.0, 15.0, "https://picsum.photos/id/102/300/300", 1 },
                    { 3, "Book C", "Author 3", "...", "333", 30.0, 27.0, 25.0, 20.0, "https://picsum.photos/id/103/300/300", 2 },
                    { 4, "Book D", "Author 4", "...", "444", 35.0, 33.0, 30.0, 25.0, "https://picsum.photos/id/104/300/300", 2 },
                    { 5, "Book E", "Author 5", "...", "555", 40.0, 38.0, 35.0, 30.0, "https://picsum.photos/id/105/300/300", 2 },
                    { 6, "Book F", "Author 6", "...", "666", 45.0, 42.0, 38.0, 32.0, "https://picsum.photos/id/106/300/300", 3 },
                    { 7, "Book G", "Author 7", "...", "777", 50.0, 47.0, 44.0, 40.0, "https://picsum.photos/id/107/300/300", 3 },
                    { 8, "Book H", "Author 8", "...", "888", 55.0, 52.0, 48.0, 45.0, "https://picsum.photos/id/108/300/300", 3 },
                    { 9, "Book I", "Author 9", "...", "999", 60.0, 58.0, 55.0, 50.0, "https://picsum.photos/id/109/300/300", 1 },
                    { 10, "Book J", "Author 10", "...", "000", 65.0, 62.0, 58.0, 55.0, "https://picsum.photos/id/110/300/300", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Products");
            migrationBuilder.DropTable(name: "Categories");
        }
    }
}
