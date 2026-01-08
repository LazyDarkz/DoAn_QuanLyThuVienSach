namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class ReviewReplyDisplayViewModel
    {
        public int ReviewReplyId { get; set; }
        public string ReplierName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

