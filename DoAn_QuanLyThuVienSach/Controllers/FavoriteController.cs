using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_QuanLyThuVienSach.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly DataContext db;

        public FavoriteController(DataContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var favorites = await db.Favorites
                .Include(f => f.Book)
                    .ThenInclude(b => b.BookAuthors)
                        .ThenInclude(ba => ba.Author)
                .Where(f => f.MemberId == memberId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int bookId, string? returnUrl = null)
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đánh dấu yêu thích.";
                return RedirectToAction("Login", "Account");
            }

            var favorite = await db.Favorites.FirstOrDefaultAsync(f => f.BookId == bookId && f.MemberId == memberId);
            if (favorite == null)
            {
                db.Favorites.Add(new Favorite
                {
                    BookId = bookId,
                    MemberId = memberId.Value
                });
                TempData["SuccessMessage"] = "Đã thêm sách vào danh sách yêu thích.";
            }
            else
            {
                db.Favorites.Remove(favorite);
                TempData["SuccessMessage"] = "Đã bỏ sách khỏi danh sách yêu thích.";
            }

            await db.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Detail", "TrangChu", new { id = bookId });
        }

        private int? GetCurrentMemberId()
        {
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (int.TryParse(memberIdStr, out var memberId))
            {
                return memberId;
            }
            return null;
        }
    }
}

