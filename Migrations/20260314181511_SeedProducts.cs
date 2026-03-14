using Microsoft.EntityFrameworkCore.Migrations;
namespace RestorantDB.Migrations
{
    public partial class SeedProducts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "�ncecik hamur, bol mozzarella ve taptaze �talyan sosuyla haz�rlanan efsane lezzet.", "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80", "Odun Ate�inde Pizza", 250.50m },
                    { 2, "%100 dana eti, karamelize so�an ve �zel �ef sosumuzla damak �atlatan bir deneyim.", "https://images.unsplash.com/photo-1550547660-d9450f859349?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80", "Gurme Kasap Burger", 220.00m },
                    { 3, "G�nl�k haz�rlanan taze makarna ve fesle�enli pesto sosun muhte�em �talyan uyumu.", "https://images.unsplash.com/photo-1473093295043-cdd812d0e601?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80", "Taze �talyan Makarnas�", 180.00m }
                });
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}


