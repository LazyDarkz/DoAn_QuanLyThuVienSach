using DoAn_QuanLyThuVienSach.Models;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class BookDetailViewModel
    {
        public Book Book { get; set; } = null!;
        public int AvailableCopies { get; set; }
        public bool IsAvailable { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public List<ReviewDisplayViewModel> Reviews { get; set; } = new();
        public ReviewInputModel NewReview { get; set; } = new ReviewInputModel();
        public bool CanReview { get; set; }
        public bool HasExistingReview { get; set; }
        public int? ExistingRating { get; set; }
        public string? ExistingComment { get; set; }
        public string SortOption { get; set; } = "newest";
        public int FavoriteCount { get; set; }
        public bool HasFavorited { get; set; }

        // Sách liên quan (cùng thể loại / tác giả)
        public List<Book> RelatedBooks { get; set; } = new();
    }
}

