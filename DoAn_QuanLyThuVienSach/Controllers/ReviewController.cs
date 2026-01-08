using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using DoAn_QuanLyThuVienSach.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_QuanLyThuVienSach.Controllers
{
    public class ReviewController : Controller
    {
        private readonly DataContext db;

        public ReviewController(DataContext context)
        {
            db = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewInputModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return RedirectToAction("Detail", "TrangChu", new { id = model.BookId });
            }

            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberIdStr) || !int.TryParse(memberIdStr, out int memberId))
            {
                TempData["ReviewError"] = "Vui lòng đăng nhập để gửi đánh giá.";
                return RedirectToAction("Login", "Account");
            }

            var bookExists = await db.Books.AnyAsync(b => b.BookId == model.BookId);
            if (!bookExists)
            {
                TempData["ReviewError"] = "Sách không tồn tại.";
                return RedirectToAction("Index", "TrangChu");
            }

            var review = await db.Reviews.FirstOrDefaultAsync(r => r.BookId == model.BookId && r.MemberId == memberId);
            if (review == null)
            {
                review = new Review
                {
                    BookId = model.BookId,
                    MemberId = memberId,
                    Rating = model.Rating,
                    Comment = model.Comment,
                    CreatedAt = DateTime.UtcNow
                };
                db.Reviews.Add(review);
                TempData["ReviewSuccess"] = "Gửi đánh giá thành công!";
            }
            else
            {
                review.Rating = model.Rating;
                review.Comment = model.Comment;
                review.UpdatedAt = DateTime.UtcNow;
                db.Reviews.Update(review);
                TempData["ReviewSuccess"] = "Cập nhật đánh giá thành công!";
            }

            await db.SaveChangesAsync();
            return RedirectToAction("Detail", "TrangChu", new { id = model.BookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int reviewId, string returnSort = "newest")
        {
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberIdStr) || !int.TryParse(memberIdStr, out int memberId))
            {
                TempData["ReviewError"] = "Vui lòng đăng nhập để thích đánh giá.";
                return RedirectToAction("Login", "Account");
            }

            var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId);
            if (review == null)
            {
                TempData["ReviewError"] = "Không tìm thấy đánh giá.";
                return RedirectToAction("Index", "TrangChu");
            }

            var existing = await db.ReviewLikes.FirstOrDefaultAsync(l => l.ReviewId == reviewId && l.MemberId == memberId);
            if (existing == null)
            {
                db.ReviewLikes.Add(new ReviewLike
                {
                    ReviewId = reviewId,
                    MemberId = memberId
                });
                TempData["ReviewSuccess"] = "Đã thích đánh giá.";
            }
            else
            {
                db.ReviewLikes.Remove(existing);
                TempData["ReviewSuccess"] = "Đã bỏ thích đánh giá.";
            }

            await db.SaveChangesAsync();
            return RedirectToAction("Detail", "TrangChu", new { id = review.BookId, sort = returnSort });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(ReviewReplyInputModel model, string returnSort = "newest")
        {
            var bookIdForRedirect = await db.Reviews
                .Where(r => r.ReviewId == model.ReviewId)
                .Select(r => (int?)r.BookId)
                .FirstOrDefaultAsync() ?? 0;

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Detail", "TrangChu", new { id = bookIdForRedirect, sort = returnSort });
            }

            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberIdStr) || !int.TryParse(memberIdStr, out int memberId))
            {
                TempData["ReviewError"] = "Vui lòng đăng nhập để trả lời.";
                return RedirectToAction("Login", "Account");
            }

            var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == model.ReviewId);
            if (review == null)
            {
                TempData["ReviewError"] = "Không tìm thấy đánh giá.";
                return RedirectToAction("Index", "TrangChu");
            }

            var reply = new ReviewReply
            {
                ReviewId = model.ReviewId,
                MemberId = memberId,
                Content = model.Content
            };

            db.ReviewReplies.Add(reply);
            await db.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Đã gửi trả lời.";
            return RedirectToAction("Detail", "TrangChu", new { id = review.BookId, sort = returnSort });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Report(ReviewReportInputModel model, string returnSort = "newest")
        {
            var bookIdForRedirect = await db.Reviews
                .Where(r => r.ReviewId == model.ReviewId)
                .Select(r => (int?)r.BookId)
                .FirstOrDefaultAsync() ?? 0;

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Detail", "TrangChu", new { id = bookIdForRedirect, sort = returnSort });
            }

            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberIdStr) || !int.TryParse(memberIdStr, out int memberId))
            {
                TempData["ReviewError"] = "Vui lòng đăng nhập để báo cáo.";
                return RedirectToAction("Login", "Account");
            }

            var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == model.ReviewId);
            if (review == null)
            {
                TempData["ReviewError"] = "Không tìm thấy đánh giá.";
                return RedirectToAction("Index", "TrangChu");
            }

            var existing = await db.ReviewReports.FirstOrDefaultAsync(r => r.ReviewId == model.ReviewId && r.MemberId == memberId && r.Status == "Pending");
            if (existing != null)
            {
                existing.Reason = model.Reason;
                existing.CreatedAt = DateTime.UtcNow;
                TempData["ReviewSuccess"] = "Đã cập nhật báo cáo trước đó.";
            }
            else
            {
                var report = new ReviewReport
                {
                    ReviewId = model.ReviewId,
                    MemberId = memberId,
                    Reason = model.Reason
                };
                db.ReviewReports.Add(report);
                TempData["ReviewSuccess"] = "Đã gửi báo cáo. Quản trị viên sẽ xem xét sớm.";
            }

            await db.SaveChangesAsync();
            return RedirectToAction("Detail", "TrangChu", new { id = review.BookId, sort = returnSort });
        }
    }
}

