namespace DoAn_QuanLyThuVienSach.ViewModel
{
    public class ReviewDisplayViewModel
    {
        public int ReviewId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int LikeCount { get; set; }
        public bool UserHasLiked { get; set; }
        public int ReplyCount => Replies.Count;
        public List<ReviewReplyDisplayViewModel> Replies { get; set; } = new();
    }
}

