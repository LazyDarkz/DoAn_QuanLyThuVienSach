using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class Favorite
    {
        [Key]
        public int FavoriteId { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Book Book { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}

