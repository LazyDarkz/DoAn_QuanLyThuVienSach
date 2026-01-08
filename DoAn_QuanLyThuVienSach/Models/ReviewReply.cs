using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class ReviewReply
    {
        [Key]
        public int ReviewReplyId { get; set; }

        [ForeignKey(nameof(Review))]
        public int ReviewId { get; set; }

        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Review Review { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}

