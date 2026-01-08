using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class ReviewReport
    {
        [Key]
        public int ReviewReportId { get; set; }

        [ForeignKey(nameof(Review))]
        public int ReviewId { get; set; }

        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ResolvedAt { get; set; }

        public string? AdminNote { get; set; }

        public Review Review { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}

