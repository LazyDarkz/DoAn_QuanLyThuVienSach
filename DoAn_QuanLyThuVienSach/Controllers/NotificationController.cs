using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_QuanLyThuVienSach.Controllers
{
    public class NotificationController : Controller
    {
        private readonly DataContext db;

        public NotificationController(DataContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return RedirectToAction("Login", "Account");

            var notifications = await db.Notifications
                .Where(n => n.MemberId == memberId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return RedirectToAction("Login", "Account");

            var notification = await db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == id && n.MemberId == memberId);
            if (notification != null)
            {
                notification.IsRead = true;
                await db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return RedirectToAction("Login", "Account");

            var unread = await db.Notifications.Where(n => n.MemberId == memberId && !n.IsRead).ToListAsync();
            foreach (var item in unread)
            {
                item.IsRead = true;
            }
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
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

