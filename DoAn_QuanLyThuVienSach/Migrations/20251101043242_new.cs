using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_QuanLyThuVienSach.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "MemberId",
                keyValue: 1,
                columns: new[] { "Name", "Password" },
                values: new object[] { "Admin", "123456" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "MemberId",
                keyValue: 1,
                columns: new[] { "Name", "Password" },
                values: new object[] { "Admin User", "$2a$10$CwTycUXWue0Thq9StjUM0uJ8x9sZC2bZPzQfM2y8x0RZB9U8p4bGi" });
        }
    }
}
