using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using DoAn_QuanLyThuVienSach.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace DoAn_QuanLyThuVienSach.Controllers
{
    public class TrangChuController : Controller
    {
        private readonly DataContext db;

        public TrangChuController() => db = new DataContext();

        public IActionResult Index(int page = 1)
        {
            int pageSize = 12; // số sách trên 1 trang

            // Danh sách sách chính hiển thị bên trái
            var books = db.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .OrderByDescending(b => b.CreatedAt)
                .ToPagedList(page, pageSize);

            var username = HttpContext.Session.GetString("Username");

            if (!string.IsNullOrEmpty(username))
                ViewBag.Username = username;

            // Populate reading list for currently logged-in user: combine active loans and recent reads from session
            var combinedReading = new List<Book>();
            var memberIdStr = HttpContext.Session.GetString("MemberId");

            //1) Active loans (books currently borrowed and not returned) that have cover image
            if (!string.IsNullOrEmpty(memberIdStr) && int.TryParse(memberIdStr, out int memberId))
            {
                var loanBooks = db.Loans
                    .Include(l => l.Book)
                    .Where(l => l.MemberId == memberId && l.DateReturned == null && !string.IsNullOrEmpty(l.Book.CoverImage))
                    .OrderByDescending(l => l.DateBorrowed)
                    .Select(l => l.Book)
                    .Distinct()
                    .ToList();

                combinedReading.AddRange(loanBooks);
            }

            //2) Recent reads tracked in session (stores list of bookIds in order most-recent-first)
            var recentJson = HttpContext.Session.GetString("RecentReads");
            if (string.IsNullOrEmpty(recentJson))
            {
                // Thử đọc từ cookie để giữ lại lịch sử khi đăng xuất (theo từng tài khoản)
                var cookieKey = GetRecentReadsCookieKey();
                recentJson = Request.Cookies[cookieKey];
            }
            if (!string.IsNullOrEmpty(recentJson))
            {
                try
                {
                    var recentIds = JsonSerializer.Deserialize<List<int>>(recentJson) ?? new List<int>();
                    if (recentIds.Any())
                    {
                        // Load books for these ids, keep order of recentIds
                        var booksById = db.Books.Where(b => recentIds.Contains(b.BookId) && !string.IsNullOrEmpty(b.CoverImage)).ToList();
                        foreach (var id in recentIds)
                        {
                            var b = booksById.FirstOrDefault(x => x.BookId == id);
                            if (b != null)
                            {
                                // avoid duplicates
                                if (!combinedReading.Any(cb => cb.BookId == b.BookId))
                                    combinedReading.Add(b);
                            }
                        }
                    }
                }
                catch
                {
                    // ignore malformed session data
                }
            }

            // Limit to 5 items cho danh sách đang đọc
            var readingList = combinedReading.Take(5).ToList();
            ViewBag.ReadingList = readingList;

            // ====== Các danh sách đề xuất / xếp hạng ======
            // Đọc nhiều: theo số lượt đọc (ViewCount), chỉ lấy sách có ViewCount > 0
            ViewBag.MostRead = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Where(b => b.ViewCount > 0)
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.CreatedAt)
                .Take(10)
                .ToList();

            // Thịnh hành: sách mới (theo CreatedAt)
            ViewBag.Trending = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .OrderByDescending(b => b.CreatedAt)
                .Take(10)
                .ToList();

            // Đề cử: theo số lượng yêu thích (Favorites), chỉ lấy sách có ít nhất 1 yêu thích
            ViewBag.Recommended = db.Books
                .Include(b => b.Favorites)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Where(b => b.Favorites.Count > 0)
                .OrderByDescending(b => b.Favorites.Count)
                .ThenByDescending(b => b.CreatedAt)
                .Take(10)
                .ToList();

            LoadMenu();

            return View(books);
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // GET: /TrangChu/Profile
        [HttpGet]
        public IActionResult Profile()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");
            else
                ViewBag.Username = username;

            var member = db.Members.FirstOrDefault(m => m.Name == username);
            if (member == null)
                return NotFound();

            var viewModel = new ProfileViewModel
            {
                Name = member.Name,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                AvatarUrl = member.AvatarUrl
            };

            return View(viewModel);
        }

        // POST: /TrangChu/Profile
        [HttpPost]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var username = HttpContext.Session.GetString("Username");

            // Đảm bảo trạng thái đăng nhập hiển thị đúng trên layout
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }
            ViewBag.Username = username;

            // Chỉ validate các trường mật khẩu nếu người dùng thực sự nhập mật khẩu mới
            if (string.IsNullOrEmpty(model.NewPassword))
            {
                ModelState.Remove("NewPassword");
                ModelState.Remove("ConfirmNewPassword");
                ModelState.Remove("CurrentPassword");
            }

            if (ModelState.IsValid)
            {
                var memberToUpdate = db.Members.FirstOrDefault(m => m.Name == username);
                if (memberToUpdate != null)
                {
                    // Cập nhật thông tin cá nhân
                    memberToUpdate.Name = model.Name;
                    memberToUpdate.PhoneNumber = model.PhoneNumber;
                    memberToUpdate.Address = model.Address;

                    // Xử lý upload avatar nếu có
                    if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                    {
                        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
                        if (!Directory.Exists(uploadsDir))
                            Directory.CreateDirectory(uploadsDir);

                        var ext = Path.GetExtension(model.AvatarFile.FileName);
                        var fileName = $"{memberToUpdate.MemberId}{ext}";
                        var filePath = Path.Combine(uploadsDir, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.AvatarFile.CopyToAsync(stream);
                        }

                        memberToUpdate.AvatarUrl = "/uploads/avatars/" + fileName;
                    }

                    // Xử lý đổi mật khẩu NẾU người dùng có nhập mật khẩu mới
                    if (!string.IsNullOrEmpty(model.NewPassword))
                    {
                        if (memberToUpdate.Password != model.CurrentPassword)
                        {
                            ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không chính xác.");
                            return View(model);
                        }
                        memberToUpdate.Password = model.NewPassword;
                        TempData["SuccessMessage"] = "Cập nhật thông tin và mật khẩu thành công!";
                    }
                    else
                        TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";

                    await db.SaveChangesAsync();
                    return RedirectToAction("Profile");
                }
            }
            return View(model);
        }

        public IActionResult Search(string keyword, int page = 1)
        {
            int pageSize = 12; // Số sách trên 1 trang
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
                ViewBag.Username = username;

            // Khởi tạo truy vấn
            IQueryable<Book> query = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category);

            // Nếu có từ khóa, áp dụng bộ lọc tìm kiếm
            if (!string.IsNullOrEmpty(keyword))
            {
                // Loại bỏ khoảng trắng thừa và chuyển sang chữ thường để tìm kiếm không phân biệt hoa thường
                string normalizedKeyword = keyword.Trim().ToLower();

                // Tìm kiếm sách theo Tiêu đề (Title) HOẶC Tác giả (Author)
                query = query.Where(b =>
                    b.Title.ToLower().Contains(normalizedKeyword) ||
                    b.BookAuthors.Any(ba => ba.Author.Name.ToLower().Contains(normalizedKeyword))
                );

                // Lưu từ khóa vào ViewBag để giữ lại trên thanh tìm kiếm sau khi gửi form
                ViewBag.Keyword = keyword;
            }

            LoadMenu();

            // Sắp xếp và phân trang kết quả
            var searchResults = query
                .OrderByDescending(b => b.CreatedAt)
                .ToPagedList(page, pageSize);

            // Lưu thông báo kết quả tìm kiếm (Tùy chọn)
            ViewBag.SearchCount = searchResults.TotalItemCount;

            // Trả về View Index (hoặc View Search riêng nếu bạn có) với kết quả phân trang
            return View("Index", searchResults);
        }

        // ===== Export / Import dữ liệu yêu thích & đang đọc =====
        [HttpGet]
        public IActionResult ExportUserData()
        {
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (!int.TryParse(memberIdStr, out var memberId))
            {
                return RedirectToAction("Login", "Account");
            }

            var favorites = db.Favorites
                .Where(f => f.MemberId == memberId)
                .Select(f => f.BookId)
                .ToList();

            var recentJson = HttpContext.Session.GetString("RecentReads");
            if (string.IsNullOrEmpty(recentJson))
            {
                var cookieKey = GetRecentReadsCookieKey();
                recentJson = Request.Cookies[cookieKey];
            }
            List<int> recentReads = new List<int>();
            if (!string.IsNullOrEmpty(recentJson))
            {
                try { recentReads = JsonSerializer.Deserialize<List<int>>(recentJson) ?? new List<int>(); } catch { }
            }

            var exportObj = new
            {
                favorites,
                recentReads
            };
            var bytes = JsonSerializer.SerializeToUtf8Bytes(exportObj, new JsonSerializerOptions { WriteIndented = true });
            return File(bytes, "application/json", "user-data.json");
        }

        public class ImportUserDataModel
        {
            public List<int>? favorites { get; set; }
            public List<int>? recentReads { get; set; }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportUserData(IFormFile file)
        {
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (!int.TryParse(memberIdStr, out var memberId))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập trước khi nhập dữ liệu.";
                return RedirectToAction("Profile");
            }

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn file JSON hợp lệ.";
                return RedirectToAction("Profile");
            }

            ImportUserDataModel? data = null;
            try
            {
                using var stream = file.OpenReadStream();
                data = await JsonSerializer.DeserializeAsync<ImportUserDataModel>(stream);
            }
            catch
            {
                TempData["ErrorMessage"] = "File JSON không hợp lệ.";
                return RedirectToAction("Profile");
            }

            // Cập nhật favorites
            if (data?.favorites != null)
            {
                var validIds = data.favorites.Distinct().ToList();
                var existing = db.Favorites.Where(f => f.MemberId == memberId);
                db.Favorites.RemoveRange(existing);
                foreach (var bid in validIds)
                {
                    if (db.Books.Any(b => b.BookId == bid))
                    {
                        db.Favorites.Add(new Favorite { BookId = bid, MemberId = memberId });
                    }
                }
            }

            // Cập nhật recent reads (session + cookie)
            if (data?.recentReads != null)
            {
                var recents = data.recentReads.Distinct().Take(10).ToList();
                var json = JsonSerializer.Serialize(recents);
                HttpContext.Session.SetString("RecentReads", json);
                var cookieKey = GetRecentReadsCookieKey();
                Response.Cookies.Append(cookieKey, json, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = false,
                    IsEssential = true
                });
            }

            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Nhập dữ liệu thành công.";
            return RedirectToAction("Profile");
        }

        /// <summary>
        /// API gợi ý tìm kiếm theo từng ký tự nhập
        /// </summary>
        [HttpGet]
        public IActionResult SearchSuggestions(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(Array.Empty<object>());

            var keyword = q.Trim().ToLower();

            var suggestions = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Where(b =>
                    b.Title.ToLower().Contains(keyword) ||
                    b.BookAuthors.Any(ba => ba.Author.Name.ToLower().Contains(keyword)) ||
                    b.BookCategories.Any(bc => bc.Category.Name.ToLower().Contains(keyword)))
                .OrderBy(b => b.Title)
                .Take(10)
                .Select(b => new
                {
                    id = b.BookId,
                    title = b.Title,
                    authors = string.Join(", ", b.BookAuthors.Select(ba => ba.Author.Name)),
                    categories = string.Join(", ", b.BookCategories.Select(bc => bc.Category.Name)),
                    cover = string.IsNullOrEmpty(b.CoverImage) ? "/images/default.jpg" : b.CoverImage
                })
                .ToList();

            return Json(suggestions);
        }

        // GET: /TrangChu/Detail/5
        public async Task<IActionResult> Detail(int id, string sort = "newest")
        {
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
                ViewBag.Username = username;

            var book = db.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories) 
                    .ThenInclude(bc => bc.Category) 
                .Include(b => b.Favorites)
                .FirstOrDefault(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            var reviewQuery = db.Reviews
                .Where(r => r.BookId == id)
                .Include(r => r.Member)
                .Include(r => r.Likes)
                .Include(r => r.Replies)
                    .ThenInclude(rr => rr.Member)
                .AsQueryable();

            reviewQuery = sort switch
            {
                "likes" => reviewQuery.OrderByDescending(r => r.Likes.Count).ThenByDescending(r => r.CreatedAt),
                "oldest" => reviewQuery.OrderBy(r => r.CreatedAt),
                _ => reviewQuery.OrderByDescending(r => r.CreatedAt)
            };

            var reviewEntities = await reviewQuery.ToListAsync();

            var reviewViewModels = reviewEntities
                .Select(r => new ReviewDisplayViewModel
                {
                    ReviewId = r.ReviewId,
                    ReviewerName = r.Member.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt,
                    LikeCount = r.Likes.Count,
                    Replies = r.Replies
                        .OrderBy(rr => rr.CreatedAt)
                        .Select(rr => new ReviewReplyDisplayViewModel
                        {
                            ReviewReplyId = rr.ReviewReplyId,
                            ReplierName = rr.Member.Name,
                            Content = rr.Content,
                            CreatedAt = rr.CreatedAt
                        })
                        .ToList()
                })
                .ToList();

            double averageRating = reviewViewModels.Any() ? Math.Round(reviewViewModels.Average(r => r.Rating), 1) : 0;

            // ========= Sách liên quan (ưu tiên cùng thể loại, sau đó cùng tác giả) =========
            var relatedBooksQuery = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Include(b => b.Favorites)
                .Where(b => b.BookId != id);

            var categoryIds = book.BookCategories.Select(bc => bc.CategoryId).ToList();
            if (categoryIds.Any())
            {
                relatedBooksQuery = relatedBooksQuery
                    .Where(b => b.BookCategories.Any(bc => categoryIds.Contains(bc.CategoryId)));
            }
            else
            {
                var authorIds = book.BookAuthors.Select(ba => ba.AuthorId).ToList();
                if (authorIds.Any())
                {
                    relatedBooksQuery = relatedBooksQuery
                        .Where(b => b.BookAuthors.Any(ba => authorIds.Contains(ba.AuthorId)));
                }
            }

            var relatedBooks = await relatedBooksQuery
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.Favorites.Count)
                .Take(8)
                .ToListAsync();

            var detailVm = new BookDetailViewModel
            {
                Book = book,
                AvailableCopies = 0,
                IsAvailable = true,
                AverageRating = averageRating,
                TotalReviews = reviewViewModels.Count,
                Reviews = reviewViewModels,
                NewReview = new ReviewInputModel
                {
                    BookId = book.BookId,
                    Rating = 5
                },
                CanReview = !string.IsNullOrEmpty(username),
                SortOption = sort,
                FavoriteCount = book.Favorites.Count,
                RelatedBooks = relatedBooks
            };

            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (!string.IsNullOrEmpty(memberIdStr) && int.TryParse(memberIdStr, out int memberId))
            {
                detailVm.HasFavorited = book.Favorites.Any(f => f.MemberId == memberId);

                foreach (var reviewVm in reviewViewModels)
                {
                    var entity = reviewEntities.First(r => r.ReviewId == reviewVm.ReviewId);
                    reviewVm.UserHasLiked = entity.Likes.Any(l => l.MemberId == memberId);
                }

                var existingReview = reviewEntities.FirstOrDefault(r => r.MemberId == memberId);
                if (existingReview != null)
                {
                    detailVm.HasExistingReview = true;
                    detailVm.ExistingRating = existingReview.Rating;
                    detailVm.ExistingComment = existingReview.Comment;
                    detailVm.NewReview.Rating = existingReview.Rating;
                    detailVm.NewReview.Comment = existingReview.Comment;
                }
            }

            return View(detailVm);
        }

        // Cho phép người dùng xóa sách khỏi danh sách đang đọc (RecentReads)
        [HttpPost]
        public IActionResult RemoveFromReadingList(int id)
        {
            try
            {
                var recentJson = HttpContext.Session.GetString("RecentReads");
                var recentIds = string.IsNullOrEmpty(recentJson)
                    ? new List<int>()
                    : JsonSerializer.Deserialize<List<int>>(recentJson) ?? new List<int>();

                recentIds.RemoveAll(x => x == id);
                HttpContext.Session.SetString("RecentReads", JsonSerializer.Serialize(recentIds));

                // Cập nhật cả cookie theo tài khoản hiện tại
                var cookieKey = GetRecentReadsCookieKey();
                Response.Cookies.Append(cookieKey, JsonSerializer.Serialize(recentIds), new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = false,
                    IsEssential = true
                });
            }
            catch
            {
                // ignore
            }

            return RedirectToAction("Index");
        }

        // GET: /TrangChu/Read/5
        [HttpGet]
        public IActionResult Read(int id)
        {
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                ViewBag.Username = username;
            }

            var book = db.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .FirstOrDefault(b => b.BookId == id);

            if (book == null) return NotFound();

            // Tăng lượt đọc
            try
            {
                book.ViewCount += 1;
                db.SaveChanges();
            }
            catch
            {
                // bỏ qua nếu có lỗi ghi lượt đọc
            }

            var vm = new BookReaderViewModel
            {
                Book = book,
                PdfPath = book.PdfFilePath
            };

            // Kiểm tra trạng thái yêu thích cho người dùng hiện tại
            try
            {
                var memberIdStr = HttpContext.Session.GetString("MemberId");
                if (!string.IsNullOrEmpty(memberIdStr) && int.TryParse(memberIdStr, out var memberId))
                {
                    vm.IsFavorited = db.Favorites.Any(f => f.BookId == id && f.MemberId == memberId);
                }
            }
            catch { }

            // Track recent read in session/cookie để không mất khi đăng xuất
            try
            {
                var recentJson = HttpContext.Session.GetString("RecentReads");
                var recentIds = string.IsNullOrEmpty(recentJson)
                    ? new List<int>()
                    : JsonSerializer.Deserialize<List<int>>(recentJson) ?? new List<int>();

                // Move id to front, keep uniqueness
                recentIds.RemoveAll(x => x == id);
                recentIds.Insert(0, id);

                // keep max 10
                if (recentIds.Count > 10) recentIds = recentIds.Take(10).ToList();

                var json = JsonSerializer.Serialize(recentIds);
                HttpContext.Session.SetString("RecentReads", json);

                // Lưu thêm cookie 30 ngày để không mất khi đăng xuất (theo từng tài khoản)
                var cookieKey = GetRecentReadsCookieKey();
                Response.Cookies.Append(cookieKey, json, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = false,
                    IsEssential = true
                });
            }
            catch
            {
                // ignore session errors
            }

            // Look for image pages in wwwroot/uploads/books/pages/{id}/
            var imagesDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "books", "pages", id.ToString());
            if (Directory.Exists(imagesDir))
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
                var files = Directory.GetFiles(imagesDir)
                    .Where(f => allowed.Contains(Path.GetExtension(f)?.ToLower()))
                    .OrderBy(f => f)
                    .Select(f => "/uploads/books/pages/" + id + "/" + Path.GetFileName(f))
                    .ToList();

                vm.PageImages = files;
            }

            return View(vm);
        }

        private void LoadMenu()
        {
            var menuData = db.CategoryGroups
                .Include(g => g.Categories.OrderBy(c => c.Name))
                .OrderBy(g => g.Name)
                .Select(g => new CategoryGroupMenuVM // SỬ DỤNG VIEW MODEL CÓ BookCount
                {
                    CategoryGroupId = g.CategoryGroupId,
                    Name = g.Name,
                    IconClass = g.IconClass,
                    Categories = g.Categories.ToList(),
                    BookCount = db.BookCategories
                        .Where(bc => bc.Category.CategoryGroupId == g.CategoryGroupId)
                        .Select(bc => bc.BookId)
                        .Distinct()
                        .Count()
                })
                .ToList();

            ViewBag.CategoryGroups = menuData; // Gán List<CategoryGroupMenuVM>
        }

        // Tạo key cookie RecentReads riêng cho từng tài khoản để tránh trùng lặp giữa các user
        private string GetRecentReadsCookieKey()
        {
            var memberIdStr = HttpContext.Session.GetString("MemberId");
            if (!string.IsNullOrEmpty(memberIdStr))
            {
                return $"RecentReads_{memberIdStr}";
            }

            // Khách chưa đăng nhập
            return "RecentReads_Guest";
        }
    }
}
