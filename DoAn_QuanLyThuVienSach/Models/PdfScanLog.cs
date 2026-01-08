using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class PdfScanLog
    {
        [Key]
        public int PdfScanLogId { get; set; }

        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Title { get; set; }

        [MaxLength(255)]
        public string? Author { get; set; }

        [MaxLength(255)]
        public string? Publisher { get; set; }

        public int? PublicationYear { get; set; }

        // Danh sách thể loại được đề xuất (chuỗi, phân tách bằng dấu phẩy)
        public string SuggestedCategories { get; set; } = string.Empty;

        // Một đoạn text xem trước (rút gọn) để admin hình dung nội dung
        public string? ExtractedTextPreview { get; set; }

        public DateTime CreatedAt { get; set; }

        // Đánh dấu đã được admin xem / xử lý
        public bool IsReviewed { get; set; }

        // Liên kết tới Book (nếu sau này đã tạo sách từ log này)
        [ForeignKey("Book")]
        public int? BookId { get; set; }
        public virtual Book? Book { get; set; }
    }
}


