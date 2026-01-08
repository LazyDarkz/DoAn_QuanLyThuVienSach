using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_QuanLyThuVienSach.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }

        [ForeignKey("Role")]
        public int RoleId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public DateTime DateCreated { get; set; }

        // Avatar của thành viên (đường dẫn tương đối /uploads/avatars/...)
        public string? AvatarUrl { get; set; }

        public virtual Role Role { get; set; } = null!;

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        public virtual ICollection<ReviewLike> ReviewLikes { get; set; } = new List<ReviewLike>();

        public virtual ICollection<ReviewReply> ReviewReplies { get; set; } = new List<ReviewReply>();

        public virtual ICollection<ReviewReport> ReviewReports { get; set; } = new List<ReviewReport>();

        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public Member() { }
    }
}
