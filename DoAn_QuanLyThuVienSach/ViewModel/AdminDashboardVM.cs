namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class AdminDashboardVM
    {
        public string CurrentModule { get; set; } = string.Empty;

        // Tổng lượt đọc (sum ViewCount)
        public long TotalViews { get; set; }

        // Tổng lượt thích
        public long TotalFavorites { get; set; }

        // Số sách mới trong 30 ngày
        public int NewBooksLast30Days { get; set; }

        // Dữ liệu top sách (cho biểu đồ cột)
        public List<string> TopBookTitles { get; set; } = new();
        public List<int> TopBookViews { get; set; } = new();
        public List<int> TopBookFavorites { get; set; } = new();

        // Dữ liệu theo ngày 7 ngày gần nhất
        public List<string> Last7DaysLabels { get; set; } = new();
        public List<int> Last7DaysNewBooks { get; set; } = new();
    }
}
