using System.ComponentModel.DataAnnotations;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class ReviewInputModel
    {
        [Required]
        public int BookId { get; set; }

        [Range(1, 5, ErrorMessage = "Vui lòng chọn số sao từ 1 đến 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá.")]
        [StringLength(1000, ErrorMessage = "Đánh giá tối đa 1000 ký tự.")]
        public string Comment { get; set; } = string.Empty;
    }
}

