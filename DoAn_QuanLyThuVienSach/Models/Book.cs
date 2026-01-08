using System.ComponentModel.DataAnnotations;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        public string Title { get; set; }

        public int PublisherId { get; set; }

        public int PublicationYear { get; set; }

        public string? Description { get; set; }

        public string CoverImage { get; set; }

        public int TotalCopies { get; set; }

        // Số lượt đọc (mở trang Read)
        public int ViewCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? PdfFilePath { get; set; }

        public virtual Publisher Publisher { get; set; } = null!;

        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

        public virtual ICollection<Loan> Loans { get; set; } = null!;

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public Book() { }
    }
}
