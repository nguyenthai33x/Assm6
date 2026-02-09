using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodStoreAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTrangThai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "8c65ad92-4aa7-4a82-b9bf-8ca541537429", "19cf8c37-ec39-4a9c-b7c5-e029a208e833" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "MaNguoiDung",
                keyValue: "19cf8c37-ec39-4a9c-b7c5-e029a208e833");

            migrationBuilder.AddColumn<bool>(
                name: "TrangThai",
                table: "MonAns",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TrangThai",
                table: "LoaiMons",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "MonAns");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "LoaiMons");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "MaNguoiDung", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "GioiTinh", "HoTen", "Id", "LockoutEnabled", "LockoutEnd", "MaVaiTro", "MatKhau", "NgaySinh", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SDT", "SecurityStamp", "TenVaiTro", "TrangThai", "TwoFactorEnabled", "UserName" },
                values: new object[] { "19cf8c37-ec39-4a9c-b7c5-e029a208e833", 0, "6658d055-019b-4720-9931-927a4b9aa562", "admin@gmail.com", true, "Nam", "Administrator", "b773968d-0f5c-4afe-acc0-9cae7c13cd22", false, null, "Admin", "AQAAAAIAAYagAAAAEADr4Z6abIasySqrCWHafglx889thyxRIzJknxWbHWuT1ULrezQyT76ub2LCkh6ZXw==", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", null, null, false, "0123456789", "9f7e68c2-c241-44c0-ba93-cffa7692efdd", "Admin", true, false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "8c65ad92-4aa7-4a82-b9bf-8ca541537429", "19cf8c37-ec39-4a9c-b7c5-e029a208e833" });
        }
    }
}
