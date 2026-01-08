using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Book Book { get; set; } = null!;

        public Member Member { get; set; } = null!;

        public ICollection<ReviewLike> Likes { get; set; } = new List<ReviewLike>();

        public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();

        public ICollection<ReviewReport> Reports { get; set; } = new List<ReviewReport>();
    }
}

