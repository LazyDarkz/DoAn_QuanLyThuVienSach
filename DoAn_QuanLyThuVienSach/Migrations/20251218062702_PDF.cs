using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DoAn_QuanLyThuVienSach.Migrations
{
    /// <inheritdoc />
    public partial class PDF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CategoryGroups",
                columns: new[] { "CategoryGroupId", "IconClass", "Name" },
                values: new object[,]
                {
                    { 1, "fas fa-book-reader", "Văn học - Nghệ thuật" },
                    { 2, "fas fa-flask", "Khoa học - Công nghệ" },
                    { 3, "fas fa-chart-line", "Kinh tế - Xã hội" },
                    { 4, "fas fa-graduation-cap", "Giáo dục - Tham khảo" },
                    { 5, "fas fa-heart", "Sức khỏe - Đời sống" },
                    { 6, "fas fa-running", "Thể thao - Giải trí" },
                    { 7, "fas fa-book", "Chung" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryGroupId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Các tác phẩm tiểu thuyết văn học", "Tiểu thuyết" },
                    { 2, 1, "Tuyển tập truyện ngắn", "Truyện ngắn" },
                    { 3, 1, "Tuyển tập thơ và thơ ca", "Thơ ca" },
                    { 4, 1, "Các tác phẩm văn học cổ điển", "Văn học cổ điển" },
                    { 5, 1, "Văn học đương đại và hiện đại", "Văn học hiện đại" },
                    { 6, 1, "Sách về nghệ thuật và hội họa", "Nghệ thuật" },
                    { 7, 1, "Sách về âm nhạc và nhạc lý", "Âm nhạc" },
                    { 8, 1, "Sách về điện ảnh và phim ảnh", "Điện ảnh" },
                    { 9, 2, "Sách về khoa học tự nhiên", "Khoa học tự nhiên" },
                    { 10, 2, "Sách về vật lý học", "Vật lý" },
                    { 11, 2, "Sách về hóa học", "Hóa học" },
                    { 12, 2, "Sách về sinh học", "Sinh học" },
                    { 13, 2, "Sách về công nghệ thông tin và lập trình", "Công nghệ thông tin" },
                    { 14, 2, "Sách về kỹ thuật và công nghệ", "Kỹ thuật" },
                    { 15, 2, "Sách về toán học", "Toán học" },
                    { 16, 2, "Sách về thiên văn và vũ trụ", "Thiên văn học" },
                    { 17, 3, "Sách về kinh tế học", "Kinh tế" },
                    { 18, 3, "Sách về tài chính và đầu tư", "Tài chính" },
                    { 19, 3, "Sách về kinh doanh và quản trị", "Kinh doanh" },
                    { 20, 3, "Sách về marketing và quảng cáo", "Marketing" },
                    { 21, 3, "Sách về lịch sử", "Lịch sử" },
                    { 22, 3, "Sách về địa lý", "Địa lý" },
                    { 23, 3, "Sách về chính trị", "Chính trị" },
                    { 24, 3, "Sách về xã hội học", "Xã hội học" },
                    { 25, 3, "Sách về triết học", "Triết học" },
                    { 26, 4, "Sách giáo dục và giảng dạy", "Giáo dục" },
                    { 27, 4, "Sách giáo khoa các cấp", "Sách giáo khoa" },
                    { 28, 4, "Từ điển và tra cứu", "Từ điển" },
                    { 29, 4, "Bách khoa toàn thư", "Bách khoa toàn thư" },
                    { 30, 4, "Sách tham khảo học tập", "Sách tham khảo" },
                    { 31, 4, "Sách học ngoại ngữ", "Ngoại ngữ" },
                    { 32, 4, "Sách về kỹ năng sống", "Kỹ năng sống" },
                    { 33, 5, "Sách về y học và sức khỏe", "Y học" },
                    { 34, 5, "Sách về sức khỏe và dinh dưỡng", "Sức khỏe" },
                    { 35, 5, "Sách về tâm lý học", "Tâm lý học" },
                    { 36, 5, "Sách về nấu ăn và ẩm thực", "Nấu ăn" },
                    { 37, 5, "Sách về làm đẹp và thời trang", "Làm đẹp" },
                    { 38, 5, "Sách về nuôi dạy con cái", "Nuôi dạy con" },
                    { 39, 5, "Sách về phong thủy", "Phong thủy" },
                    { 40, 6, "Sách về thể thao", "Thể thao" },
                    { 41, 6, "Sách về du lịch và khám phá", "Du lịch" },
                    { 42, 6, "Sách về trò chơi và giải trí", "Trò chơi" },
                    { 43, 6, "Truyện tranh và manga", "Truyện tranh" },
                    { 44, 6, "Tự truyện và hồi ký", "Tự truyện" },
                    { 45, 6, "Tiểu sử danh nhân", "Tiểu sử" },
                    { 46, 7, "Sách về tôn giáo và tín ngưỡng", "Tôn giáo" },
                    { 47, 7, "Sách về tâm linh", "Tâm linh" },
                    { 48, 7, "Sách về văn hóa", "Văn hóa" },
                    { 49, 7, "Sách về pháp luật", "Pháp luật" },
                    { 50, 7, "Các thể loại khác", "Khác" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CategoryGroups",
                keyColumn: "CategoryGroupId",
                keyValue: 7);
        }
    }
}
