using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_QuanLyThuVienSach.Migrations
{
    /// <inheritdoc />
    public partial class AddPdfScanLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PdfScanLogs",
                columns: table => new
                {
                    PdfScanLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Author = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Publisher = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PublicationYear = table.Column<int>(type: "int", nullable: true),
                    SuggestedCategories = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExtractedTextPreview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsReviewed = table.Column<bool>(type: "bit", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PdfScanLogs", x => x.PdfScanLogId);
                    table.ForeignKey(
                        name: "FK_PdfScanLogs_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PdfScanLogs_BookId",
                table: "PdfScanLogs",
                column: "BookId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PdfScanLogs");
        }
    }
}
