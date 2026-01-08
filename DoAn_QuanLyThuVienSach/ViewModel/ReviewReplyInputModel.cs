using System.ComponentModel.DataAnnotations;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class ReviewReplyInputModel
    {
        [Required]
        public int ReviewId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung trả lời.")]
        [StringLength(1000, ErrorMessage = "Trả lời tối đa 1000 ký tự.")]
        public string Content { get; set; } = string.Empty;
    }
}

