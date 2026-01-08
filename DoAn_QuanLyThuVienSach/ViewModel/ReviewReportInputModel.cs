using System.ComponentModel.DataAnnotations;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class ReviewReportInputModel
    {
        [Required]
        public int ReviewId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do báo cáo.")]
        [StringLength(500, ErrorMessage = "Lý do tối đa 500 ký tự.")]
        public string Reason { get; set; } = string.Empty;
    }
}

