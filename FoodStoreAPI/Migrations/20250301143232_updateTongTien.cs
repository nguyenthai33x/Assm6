using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodStoreAPI.Migrations
{
    /// <inheritdoc />
    public partial class updateTongTien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TongTien",
                table: "LichSuDatHangs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongTien",
                table: "HoaDons",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TongTien",
                table: "LichSuDatHangs");

            migrationBuilder.DropColumn(
                name: "TongTien",
                table: "HoaDons");
        }
    }
}
