using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using DoAn_QuanLyThuVienSach.Services;
using DoAn_QuanLyThuVienSach.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly DataContext db;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly PdfScanService _pdfScanService;

    public AdminController(DataContext db, IWebHostEnvironment webHostEnvironment, PdfScanService pdfScanService)
    {
        this.db = db;
        _webHostEnvironment = webHostEnvironment;
        _pdfScanService = pdfScanService;
    }

    #region Trang chính & Tìm kiếm / Dashboard
    public IActionResult Index(string module = "dashboard", string searchString = "")
    {
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentModule"] = module;

        var vm = new AdminDashboardVM
        {
            CurrentModule = module
        };

        if (module.Equals("dashboard", StringComparison.OrdinalIgnoreCase))
        {
            ViewData["Title"] = "Tổng quan hệ thống";

            // Tổng lượt đọc & lượt thích
            vm.TotalViews = db.Books.Sum(b => (long)b.ViewCount);
            vm.TotalFavorites = db.Favorites.LongCount();

            // Sách mới 30 ngày
            var fromDate = DateTime.UtcNow.AddDays(-30);
            vm.NewBooksLast30Days = db.Books.Count(b => b.CreatedAt >= fromDate);

            // Top sách theo lượt đọc + thích
            var topBooks = db.Books
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.Favorites.Count)
                .Take(10)
                .Select(b => new
                {
                    b.Title,
                    b.ViewCount,
                    FavoriteCount = b.Favorites.Count
                })
                .ToList();

            vm.TopBookTitles = topBooks.Select(b => b.Title).ToList();
            vm.TopBookViews = topBooks.Select(b => b.ViewCount).ToList();
            vm.TopBookFavorites = topBooks.Select(b => b.FavoriteCount).ToList();

            // 7 ngày gần nhất: số sách mới mỗi ngày
            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.UtcNow.Date.AddDays(-i);
                var nextDay = day.AddDays(1);
                vm.Last7DaysLabels.Add(day.ToString("dd/MM"));
                vm.Last7DaysNewBooks.Add(
                    db.Books.Count(b => b.CreatedAt >= day && b.CreatedAt < nextDay)
                );
            }

            ViewData["Title"] = "Dashboard quản trị";
            ViewData["PartialViewName"] = null;
            ViewData["ModuleData"] = null;
            return View(vm);
        }

        switch (module.ToLower())
        {
            case "pdfscanlog":
                var logs = db.PdfScanLogs
                    .OrderBy(l => l.IsReviewed)
                    .ThenByDescending(l => l.CreatedAt)
                    .ToList();
                ViewData["ModuleData"] = logs;
                ViewData["Title"] = "Log quét PDF";
                ViewData["PartialViewName"] = "_PdfScanLogList";
                break;
            case "author":
                var authors = db.Authors.AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    authors = authors.Where(a => a.Name.Contains(searchString));
                ViewData["ModuleData"] = authors.ToList();
                ViewData["Title"] = "Quản lý Tác giả";
                ViewData["PartialViewName"] = "_AuthorList";
                break;
            case "publisher":
                var publishers = db.Publishers.AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    publishers = publishers.Where(p => p.Name.Contains(searchString));
                ViewData["ModuleData"] = publishers.ToList();
                ViewData["Title"] = "Quản lý Nhà Xuất Bản";
                ViewData["PartialViewName"] = "_PublisherList";
                break;
            case "category":
                var categories = db.Categories.Include(c => c.CategoryGroup).AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    categories = categories.Where(c => c.Name.Contains(searchString));
                ViewData["ModuleData"] = categories.ToList();
                ViewData["Title"] = "Quản lý Thể loại";
                ViewData["PartialViewName"] = "_CategoryList";
                break;
            case "loan":
                var loans = db.Loans.Include(l => l.Book).Include(l => l.Member).AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    loans = loans.Where(l => l.Book.Title.Contains(searchString) || l.Member.Name.Contains(searchString));
                ViewData["ModuleData"] = loans.ToList();
                ViewData["Title"] = "Quản lý Mượn Sách";
                ViewData["PartialViewName"] = "_LoanList";
                break;
            case "member":
                var members = db.Members.Include(m => m.Role).AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    members = members.Where(m => m.Name.Contains(searchString) || m.Email.Contains(searchString));
                ViewData["ModuleData"] = members.ToList();
                ViewData["Title"] = "Quản lý Tài khoản";
                ViewData["PartialViewName"] = "_MemberList";
                break;
            case "categorygroup":
                var categoryGroups = db.CategoryGroups.AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    categoryGroups = categoryGroups.Where(cg => cg.Name.Contains(searchString));
                ViewData["ModuleData"] = categoryGroups.ToList();
                ViewData["Title"] = "Quản lý Nhóm Thể loại";
                ViewData["PartialViewName"] = "_CategoryGroupList";
                break;
            case "reviewreport":
                var reports = db.ReviewReports
                    .Include(r => r.Member)
                    .Include(r => r.Review)
                        .ThenInclude(rv => rv.Book)
                    .OrderBy(r => r.Status)
                    .ThenByDescending(r => r.CreatedAt)
                    .ToList();
                ViewData["ModuleData"] = reports;
                ViewData["Title"] = "Báo cáo đánh giá";
                ViewData["PartialViewName"] = "_ReviewReportList";
                break;
            case "book":
            default:
                var books = db.Books.Include(b => b.Publisher).AsQueryable();
                if (!string.IsNullOrEmpty(searchString))
                    books = books.Where(b => b.Title.Contains(searchString));
                ViewData["ModuleData"] = books.ToList();
                ViewData["Title"] = "Quản lý Sách";
                ViewData["PartialViewName"] = "_BookList";
                break;
        }

        return View(vm);
    }
    #endregion

    #region Book CRUD
    // GET: /Admin/UpsertBook/5 (Edit) hoặc /Admin/UpsertBook (Create)
    public async Task<IActionResult> UpsertBook(int? id)
    {
        BookViewModel vm = new BookViewModel
        {
            AllPublishers = new SelectList(db.Publishers.ToList(), "Name", "Name"),
            AllCategories = new SelectList(db.Categories.ToList(), "Name", "Name"),
            AllAuthors = new SelectList(db.Authors.ToList(), "Name", "Name")
        };

        if (id != null) // Edit
        {
            vm.Book = await db.Books
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(b => b.BookId == id);
            if (vm.Book == null) return NotFound();
            vm.PublisherName = vm.Book.Publisher?.Name;
            vm.CategoryNames = vm.Book.BookCategories.Select(bc => bc.Category.Name).ToList();
            vm.ExistingPdfPath = vm.Book.PdfFilePath;
            vm.AuthorNames = vm.Book.BookAuthors.Select(ba => ba.Author.Name).ToList();
        }

        ViewData["Title"] = id == null ? "Thêm sách mới" : "Chỉnh sửa sách";
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> UpsertBook(BookViewModel vm)
    {
        // Bỏ qua validation cho các thuộc tính liên kết và SelectLists
        ModelState.Remove("Book.Publisher");
        ModelState.Remove("Book.BookCategories");
        ModelState.Remove("Book.BookAuthors");
        ModelState.Remove("Book.Loans");
        ModelState.Remove("AllPublishers");
        ModelState.Remove("AllCategories");
        ModelState.Remove("Book.CoverImage");
        ModelState.Remove("Book.Reviews");
        ModelState.Remove("Book.PdfFilePath");

        // Chuẩn hóa dữ liệu cho Book
        // Description có thể null, không cần chuẩn hóa

        // ==== VALIDATION BỔ SUNG ====
        if (string.IsNullOrWhiteSpace(vm.Book.Title))
        {
            ModelState.AddModelError("Book.Title", "Tiêu đề sách không được để trống.");
        }

        if (vm.Book.PublicationYear <= 0)
        {
            ModelState.AddModelError("Book.PublicationYear", "Năm xuất bản phải lớn hơn 0.");
        }

        // Kiểm tra xem người dùng có upload file khi tạo mới không
        if (vm.Book.BookId == 0 && vm.CoverImageFile == null)
        {
            ModelState.AddModelError("CoverImageFile", "Vui lòng chọn ảnh bìa khi tạo sách mới.");
        }

        // Nếu có lỗi, nạp lại các SelectList và giữ lại dữ liệu người dùng đã nhập
        if (!ModelState.IsValid)
        {
            vm.AllPublishers = new SelectList(db.Publishers.ToList(), "Name", "Name", vm.PublisherName);
            vm.AllCategories = new SelectList(db.Categories.ToList(), "Name", "Name", vm.CategoryNames);
            vm.AllAuthors = new SelectList(db.Authors.ToList(), "Name", "Name", vm.AuthorNames);

            // Nếu đang chỉnh sửa, giữ lại đường dẫn PDF hiện có
            if (vm.Book.BookId != 0)
            {
                var existing = await db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == vm.Book.BookId);
                vm.ExistingPdfPath = existing?.PdfFilePath ?? vm.Book.PdfFilePath;
            }
            else
            {
                vm.ExistingPdfPath = vm.Book.PdfFilePath;
            }

            return View("UpsertBook", vm);
        }

        if (ModelState.IsValid)
        {
            bool isNewBook = vm.Book.BookId == 0;
            Book? existingBook = null;
            if (!isNewBook)
            {
                existingBook = await db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == vm.Book.BookId);
                if (existingBook == null)
                {
                    return NotFound();
                }
            }

            // --- Xử lý Publisher ---
            // Publisher có thể để trống (null)
            if (!string.IsNullOrEmpty(vm.PublisherName))
            {
                var publisher = await db.Publishers.FirstOrDefaultAsync(p => p.Name == vm.PublisherName);
                if (publisher == null)
                {
                    publisher = new Publisher { Name = vm.PublisherName, Address = "" };
                    db.Publishers.Add(publisher);
                    await db.SaveChangesAsync(); // Lưu để lấy PublisherId
                }
                vm.Book.PublisherId = publisher.PublisherId;
            }
            else
            {
                // Nếu không có PublisherName, tìm hoặc tạo Publisher mặc định "Chưa xác định"
                var defaultPublisher = await db.Publishers.FirstOrDefaultAsync(p => p.Name == "Chưa xác định");
                if (defaultPublisher == null)
                {
                    defaultPublisher = new Publisher { Name = "Chưa xác định", Address = "" };
                    db.Publishers.Add(defaultPublisher);
                    await db.SaveChangesAsync();
                }
                vm.Book.PublisherId = defaultPublisher.PublisherId;
            }

            string coverUploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "books");
            if (!Directory.Exists(coverUploadPath))
            {
                Directory.CreateDirectory(coverUploadPath);
            }

            // --- Ảnh bìa ---
            if (vm.CoverImageFile != null)
            {
                string coverFileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.CoverImageFile.FileName);
                var coverFilePath = Path.Combine(coverUploadPath, coverFileName);
                using (var fileStream = new FileStream(coverFilePath, FileMode.Create))
                {
                    await vm.CoverImageFile.CopyToAsync(fileStream);
                }
                vm.Book.CoverImage = "/uploads/books/" + coverFileName;
            }
            else if (existingBook != null)
            {
                vm.Book.CoverImage = existingBook.CoverImage;
            }

            // --- File PDF ---
            if (vm.PdfFile != null)
                {
                if (!string.Equals(Path.GetExtension(vm.PdfFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("PdfFile", "Vui lòng tải lên file định dạng PDF.");
                    vm.AllPublishers = new SelectList(db.Publishers.ToList(), "Name", "Name", vm.PublisherName);
                    vm.AllCategories = new SelectList(db.Categories.ToList(), "Name", "Name", vm.CategoryNames);
                    vm.AllAuthors = new SelectList(db.Authors.ToList(), "Name", "Name", vm.AuthorNames);
                    vm.ExistingPdfPath = existingBook?.PdfFilePath;
                    return View("UpsertBook", vm);
                }

                string pdfUploadPath = Path.Combine(coverUploadPath, "pdf");
                if (!Directory.Exists(pdfUploadPath))
                {
                    Directory.CreateDirectory(pdfUploadPath);
                }

                string pdfFileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.PdfFile.FileName);
                var pdfFilePath = Path.Combine(pdfUploadPath, pdfFileName);
                using (var pdfStream = new FileStream(pdfFilePath, FileMode.Create))
                {
                    await vm.PdfFile.CopyToAsync(pdfStream);
                }

                vm.Book.PdfFilePath = "/uploads/books/pdf/" + pdfFileName;
                }
            else if (existingBook != null)
                {
                vm.Book.PdfFilePath = existingBook.PdfFilePath;
            }

            // --- Thêm mới hoặc Cập nhật Sách ---
            if (isNewBook) // Thêm mới
            {
                db.Books.Add(vm.Book);
                await db.SaveChangesAsync(); // lấy BookId mới
            }
            else // Cập nhật
            {
                db.Books.Update(vm.Book);
                var existingCategories = db.BookCategories.Where(bc => bc.BookId == vm.Book.BookId);
                db.BookCategories.RemoveRange(existingCategories);
                var existingAuthors = db.BookAuthors.Where(ba => ba.BookId == vm.Book.BookId);
                db.BookAuthors.RemoveRange(existingAuthors);
                await db.SaveChangesAsync(); // Lưu thông tin sách và loại bỏ thể loại cũ
            }

            // --- Xử lý Categories ---
            if (vm.CategoryNames != null && vm.CategoryNames.Any())
            {
                foreach (var catName in vm.CategoryNames)
                {
                    var category = await db.Categories.FirstOrDefaultAsync(c => c.Name == catName);
                    if (category == null)
                    {
                        var defaultCategoryGroup = await db.CategoryGroups.FirstOrDefaultAsync();
                        if (defaultCategoryGroup == null)
                        {
                            ModelState.AddModelError("CategoryNames", $"Thể loại '{catName}' chưa tồn tại và không thể tạo mới vì chưa có nhóm thể loại nào. Vui lòng tạo nhóm thể loại trước.");
                            vm.AllPublishers = new SelectList(db.Publishers.ToList(), "Name", "Name", vm.PublisherName);
                            vm.AllCategories = new SelectList(db.Categories.ToList(), "Name", "Name", vm.CategoryNames);
                            vm.AllAuthors = new SelectList(db.Authors.ToList(), "Name", "Name", vm.AuthorNames);
                            vm.ExistingPdfPath = existingBook?.PdfFilePath ?? vm.Book.PdfFilePath;
                            return View("UpsertBook", vm);
                        }

                        category = new Category { Name = catName, Description = "", CategoryGroupId = defaultCategoryGroup.CategoryGroupId };
                        db.Categories.Add(category);
                        await db.SaveChangesAsync(); // Lưu để lấy CategoryId
                    }
                    db.BookCategories.Add(new BookCategory { CategoryId = category.CategoryId, BookId = vm.Book.BookId });
                }
                await db.SaveChangesAsync();
            }

            // --- Xử lý Authors ---
            if (vm.AuthorNames != null && vm.AuthorNames.Any())
            {
                foreach (var authorName in vm.AuthorNames)
                {
                    if (string.IsNullOrWhiteSpace(authorName))
                        continue;

                    var author = await db.Authors.FirstOrDefaultAsync(a => a.Name == authorName);
                    if (author == null)
                    {
                        author = new Author { Name = authorName, Bio = "" };
                        db.Authors.Add(author);
                        await db.SaveChangesAsync();
                    }
                    db.BookAuthors.Add(new BookAuthor { AuthorId = author.AuthorId, BookId = vm.Book.BookId });
                }
            await db.SaveChangesAsync();
            }

            if (isNewBook)
            {
                await SendNewBookNotificationsAsync(vm.Book);
            }

            TempData["SuccessMessage"] = isNewBook ? "Thêm sách thành công!" : "Cập nhật sách thành công!";
            return RedirectToAction("Index", new { module = "book" });
        }

        // Nếu lỗi, quay về form
        var errors = ModelState.Where(x => x.Value.Errors.Count > 0).Select(x => $"[{x.Key}]: {x.Value.Errors.First().ErrorMessage}").ToList();
        TempData["ErrorMessage"] = "Lỗi validation: " + string.Join(" | ", errors);
        vm.AllPublishers = new SelectList(db.Publishers.ToList(), "Name", "Name", vm.PublisherName);
        vm.AllCategories = new SelectList(db.Categories.ToList(), "Name", "Name", vm.CategoryNames);
        vm.AllAuthors = new SelectList(db.Authors.ToList(), "Name", "Name", vm.AuthorNames);
        vm.ExistingPdfPath = vm.Book.PdfFilePath;
        return View("UpsertBook", vm);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await db.Books.FindAsync(id);
        if (book != null)
        {
            db.Books.Remove(book);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa sách '{book.Title}' thành công!";
        }
        return RedirectToAction("Index", new { module = "book" });
    }
    #endregion

    #region Category CRUD
    // GET: /Admin/UpsertCategory/5 (Edit) hoặc /Admin/UpsertCategory (Create)
    public async Task<IActionResult> UpsertCategory(int? id)
    {
        CategoryViewModel vm = new CategoryViewModel
        {
            Category = new Category(),
            // Lấy danh sách Nhóm thể loại từ DB để đưa vào dropdown
            CategoryGroupList = new SelectList(db.CategoryGroups.ToList(), "CategoryGroupId", "Name")
        };

        if (id == null) // Thêm mới
        {
            ViewData["Title"] = "Thêm thể loại mới";
            return View(vm);
        }
        else // Chỉnh sửa
        {
            vm.Category = await db.Categories.FindAsync(id);
            if (vm.Category == null) return NotFound();

            ViewData["Title"] = "Chỉnh sửa thể loại";
            return View(vm);
        }
    }

    // POST: /Admin/UpsertCategory
    [HttpPost]
    public async Task<IActionResult> UpsertCategory(CategoryViewModel vm)
    {
        ModelState.Remove("Category.CategoryGroup");

        // Kiểm tra CategoryGroupId có tồn tại không
        if (vm.Category.CategoryGroupId > 0)
        {
            var categoryGroupExists = await db.CategoryGroups.AnyAsync(cg => cg.CategoryGroupId == vm.Category.CategoryGroupId);
            if (!categoryGroupExists)
            {
                ModelState.AddModelError("Category.CategoryGroupId", "Nhóm thể loại không tồn tại. Vui lòng chọn nhóm thể loại hợp lệ.");
            }
        }

        if (ModelState.IsValid)
        {
            if (vm.Category.CategoryId == 0) // Thêm mới
            {
                await db.Categories.AddAsync(vm.Category);
                TempData["SuccessMessage"] = "Thêm thể loại thành công!";
            }
            else // Cập nhật
            {
                db.Categories.Update(vm.Category);
                TempData["SuccessMessage"] = "Cập nhật thể loại thành công!";
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index", new { module = "category" });
        }

        // Nếu lỗi, nạp lại danh sách và quay về form
        vm.CategoryGroupList = new SelectList(db.CategoryGroups.ToList(), "CategoryGroupId", "Name", vm.Category.CategoryGroupId);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category != null)
        {
            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa thể loại thành công!";
        }
        return RedirectToAction("Index", new { module = "category" });
    }
    #endregion

    #region Author CRUD
    public async Task<IActionResult> UpsertAuthor(int? id)
    {
        if (id == null)
        {
            ViewData["Title"] = "Thêm tác giả";
            return View(new Author());
        }

        var author = await db.Authors.FindAsync(id);
        if (author == null) return NotFound();
        ViewData["Title"] = "Chỉnh sửa tác giả";
        return View(author);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertAuthor(Author author)
    {
        if (ModelState.IsValid)
        {
            if (author.AuthorId == 0)
            {
                db.Authors.Add(author);
                TempData["SuccessMessage"] = "Thêm tác giả thành công!";
            }
            else
        {
            db.Authors.Update(author);
                TempData["SuccessMessage"] = "Cập nhật tác giả thành công!";
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index", new { module = "author" });
        }
        ViewData["Title"] = author.AuthorId == 0 ? "Thêm tác giả" : "Chỉnh sửa tác giả";
        return View(author);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await db.Authors.FindAsync(id);
        if (author != null)
        {
            db.Authors.Remove(author);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xoá tác giả thành công!";
        }
        return RedirectToAction("Index", new { module = "author" });
    }
    #endregion

    #region Publisher CRUD
    public async Task<IActionResult> UpsertPublisher(int? id)
    {
        if (id == null)
        {
            ViewData["Title"] = "Thêm nhà xuất bản";
            return View(new Publisher());
        }

        var publisher = await db.Publishers.FindAsync(id);
        if (publisher == null) return NotFound();
        ViewData["Title"] = "Chỉnh sửa nhà xuất bản";
        return View(publisher);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertPublisher(Publisher publisher)
    {
        if (ModelState.IsValid)
        {
            if (publisher.PublisherId == 0)
            {
                db.Publishers.Add(publisher);
                TempData["SuccessMessage"] = "Thêm nhà xuất bản thành công!";
            }
            else
        {
            db.Publishers.Update(publisher);
                TempData["SuccessMessage"] = "Cập nhật nhà xuất bản thành công!";
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index", new { module = "publisher" });
        }
        ViewData["Title"] = publisher.PublisherId == 0 ? "Thêm nhà xuất bản" : "Chỉnh sửa nhà xuất bản";
        return View(publisher);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePublisher(int id)
    {
        var publisher = await db.Publishers.FindAsync(id);
        if (publisher != null)
        {
            db.Publishers.Remove(publisher);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xoá nhà xuất bản thành công!";
        }
        return RedirectToAction("Index", new { module = "publisher" });
    }
    #endregion

    #region Loan Edit
    public async Task<IActionResult> EditLoan(int id)
    {
        var loan = await db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .FirstOrDefaultAsync(l => l.LoanId == id);
        if (loan == null) return NotFound();
        ViewData["Title"] = "Chỉnh sửa lượt mượn";
        return View(loan);
    }

    [HttpPost]
    public async Task<IActionResult> EditLoan(Loan loan)
    {
        ModelState.Remove("Book");
        ModelState.Remove("Member");

        // Kiểm tra BookId có tồn tại không
        if (loan.BookId > 0)
        {
            var bookExists = await db.Books.AnyAsync(b => b.BookId == loan.BookId);
            if (!bookExists)
            {
                ModelState.AddModelError("BookId", "Sách không tồn tại. Vui lòng chọn sách hợp lệ.");
            }
        }
        else
        {
            ModelState.AddModelError("BookId", "Vui lòng chọn sách.");
        }

        // Kiểm tra MemberId có tồn tại không
        if (loan.MemberId > 0)
        {
            var memberExists = await db.Members.AnyAsync(m => m.MemberId == loan.MemberId);
            if (!memberExists)
            {
                ModelState.AddModelError("MemberId", "Thành viên không tồn tại. Vui lòng chọn thành viên hợp lệ.");
            }
        }
        else
        {
            ModelState.AddModelError("MemberId", "Vui lòng chọn thành viên.");
        }

        if (ModelState.IsValid)
        {
            db.Loans.Update(loan);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật lượt mượn thành công!";
            return RedirectToAction("Index", new { module = "loan" });
        }
        return View(loan);
    }
    #endregion

    #region Member CRUD
    public async Task<IActionResult> UpsertMember(int? id)
    {
        MemberViewModel vm = new MemberViewModel
        {
            Member = new Member(),
            RoleList = new SelectList(db.Roles.ToList(), "RoleId", "RoleName")
        };
        if (id != null)
        {
            vm.Member = await db.Members.FindAsync(id);
            if (vm.Member == null) return NotFound();
        }
        ViewData["Title"] = id == null ? "Thêm thành viên mới" : "Chỉnh sửa thành viên";
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> UpsertMember(MemberViewModel vm)
    {
        ModelState.Remove("Member.Role");
        
        // Kiểm tra RoleId có tồn tại không
        if (vm.Member.RoleId > 0)
        {
            var roleExists = await db.Roles.AnyAsync(r => r.RoleId == vm.Member.RoleId);
            if (!roleExists)
            {
                ModelState.AddModelError("Member.RoleId", "Vai trò không tồn tại. Vui lòng chọn vai trò hợp lệ.");
            }
        }
        else
        {
            ModelState.AddModelError("Member.RoleId", "Vui lòng chọn vai trò.");
        }
        
        // CẢI TIẾN: Kiểm tra email trùng lặp khi tạo mới
        if (vm.Member.MemberId == 0 && await db.Members.AnyAsync(m => m.Email == vm.Member.Email))
        {
            ModelState.AddModelError("Member.Email", "Email này đã được sử dụng.");
        }

        // Bỏ qua validation cho password khi edit mà không thay đổi
        if (vm.Member.MemberId != 0 && string.IsNullOrEmpty(vm.Member.Password))
        {
            ModelState.Remove("Member.Password");
        }

        if (ModelState.IsValid)
        {
            if (vm.Member.MemberId == 0) // Thêm mới
            {
                // LƯU Ý BẢO MẬT: Cần mã hóa mật khẩu trước khi lưu vào DB
                // vm.Member.Password = HashPassword(vm.Member.Password);
                vm.Member.DateCreated = DateTime.Now;
                await db.Members.AddAsync(vm.Member);
                TempData["SuccessMessage"] = "Thêm thành viên mới thành công!";
            }
            else // Cập nhật
            {
                var memberFromDb = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.MemberId == vm.Member.MemberId);
                if (string.IsNullOrEmpty(vm.Member.Password))
                {
                    // Giữ lại mật khẩu cũ nếu không nhập mật khẩu mới
                    vm.Member.Password = memberFromDb.Password;
                }
                else
                {
                    // LƯU Ý BẢO MẬT: Cần mã hóa mật khẩu mới
                    // vm.Member.Password = HashPassword(vm.Member.Password);
                }
                vm.Member.DateCreated = memberFromDb.DateCreated; // Giữ lại ngày tạo ban đầu
                db.Members.Update(vm.Member);
                TempData["SuccessMessage"] = "Cập nhật thành viên thành công!";
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index", new { module = "member" });
        }

        vm.RoleList = new SelectList(db.Roles.ToList(), "RoleId", "RoleName");
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await db.Members.FindAsync(id);
        if (member != null)
        {
            db.Members.Remove(member);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa thành viên '{member.Name}'!";
        }
        return RedirectToAction("Index", new { module = "member" });
    }
    #endregion

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResolveReviewReport(int id, string actionType, string? adminNote)
    {
        var report = await db.ReviewReports
            .Include(r => r.Review)
                .ThenInclude(rv => rv.Book)
            .Include(r => r.Member)
            .FirstOrDefaultAsync(r => r.ReviewReportId == id);
        if (report == null) return NotFound();

        bool reviewDeleted = false;
        var relatedBookId = report.Review?.BookId;
        string bookTitle = report.Review?.Book?.Title ?? "đánh giá";

        if (actionType == "delete" && report.Review != null)
        {
            db.Reviews.Remove(report.Review);
            reviewDeleted = true;
        }

        report.Status = "Resolved";
        report.AdminNote = adminNote;
        report.ResolvedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        await NotifyReporterAsync(report.MemberId, relatedBookId, reviewDeleted, adminNote, bookTitle);

        TempData["SuccessMessage"] = reviewDeleted
            ? $"Đã xoá đánh giá liên quan đến sách '{bookTitle}' và gửi phản hồi cho người báo cáo."
            : $"Đã xử lý báo cáo về sách '{bookTitle}' và gửi phản hồi cho người báo cáo.";

        return RedirectToAction("Index", new { module = "reviewreport" });
    }

    private async Task NotifyReporterAsync(int? memberId, int? bookId, bool reviewDeleted, string? adminNote, string bookTitle)
    {
        if (memberId == null)
            return;

        var statusText = reviewDeleted ? "đã được xoá" : "được giữ lại";
        var message = $"Đánh giá về '{bookTitle}' bạn đã báo cáo {statusText}.";
        if (!string.IsNullOrWhiteSpace(adminNote))
        {
            message += $" Ghi chú từ quản trị viên: {adminNote}";
        }

        db.Notifications.Add(new Notification
        {
            MemberId = memberId,
            BookId = bookId,
            Title = "Kết quả báo cáo đánh giá",
            Message = message,
            NotificationType = "review-report"
        });
        await db.SaveChangesAsync();
    }

    private async Task SendNewBookNotificationsAsync(Book book)
    {
        var memberIds = await db.Members.Select(m => m.MemberId).ToListAsync();

        // Giới hạn độ dài để tránh lỗi "String or binary data would be truncated"
        string rawTitle = $"Sách mới: {book.Title}";
        string notificationTitle = rawTitle.Length > 100
            ? rawTitle.Substring(0, 97) + "..."
            : rawTitle;

        string rawMessage = $"Cuốn sách \"{book.Title}\" đã được thêm vào thư viện. Hãy xem ngay!";
        string notificationMessage = rawMessage.Length > 500
            ? rawMessage.Substring(0, 497) + "..."
            : rawMessage;

        var notifications = memberIds.Select(id => new Notification
        {
            MemberId = id,
            BookId = book.BookId,
            Title = notificationTitle,
            Message = notificationMessage,
            NotificationType = "new-book"
        });
        await db.Notifications.AddRangeAsync(notifications);
        await db.SaveChangesAsync();
    }

    #region CategoryGroup CRUD
    // GET: /Admin/UpsertCategoryGroup/5 (Edit) hoặc /Admin/UpsertCategoryGroup (Create)
    public async Task<IActionResult> UpsertCategoryGroup(int? id)
    {
        CategoryGroup group = new CategoryGroup();
        if (id != null)
        {
            group = await db.CategoryGroups.FindAsync(id);
            if (group == null) return NotFound();
        }
        ViewData["Title"] = id == null ? "Thêm Nhóm Thể loại mới" : "Chỉnh sửa Nhóm Thể loại";
        return View(group);
    }

    // POST: /Admin/UpsertCategoryGroup
    [HttpPost]
    public async Task<IActionResult> UpsertCategoryGroup(CategoryGroup group)
    {
        ModelState.Remove("Categories");
        if (ModelState.IsValid)
        {
            if (group.CategoryGroupId == 0)
            {
                await db.CategoryGroups.AddAsync(group);
                TempData["SuccessMessage"] = "Thêm Nhóm Thể loại thành công!";
            }
            else
            {
                db.CategoryGroups.Update(group);
                TempData["SuccessMessage"] = "Cập nhật Nhóm Thể loại thành công!";
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index", new { module = "categorygroup" });
        }
        return View(group);
    }

    // GET: /Admin/DetailsCategoryGroup/5
    public async Task<IActionResult> DetailsCategoryGroup(int id)
    {
        var groupWithCategories = await db.CategoryGroups
            .Include(cg => cg.Categories) // Quan trọng: Lấy kèm danh sách các thể loại con
            .FirstOrDefaultAsync(cg => cg.CategoryGroupId == id);

        if (groupWithCategories == null)
        {
            return NotFound();
        }

        ViewData["Title"] = $"Chi tiết Nhóm: {groupWithCategories.Name}";
        return View(groupWithCategories);
    }

    // POST: /Admin/DeleteCategoryGroup/5
    [HttpPost]
    public async Task<IActionResult> DeleteCategoryGroup(int id)
    {
        var group = await db.CategoryGroups.FindAsync(id);
        if (group != null)
        {
            // Cảnh báo: Nếu có thể loại đang thuộc nhóm này, việc xóa sẽ gây lỗi.
            // Cần có logic xử lý nâng cao hơn trong dự án thực tế.
            db.CategoryGroups.Remove(group);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa Nhóm Thể loại thành công!";
        }
        return RedirectToAction("Index", new { module = "categorygroup" });
    }
    #endregion

    #region PDF Scan API
    /// <summary>
    /// API endpoint để scan PDF và đề xuất thể loại cùng với metadata
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ScanPdfForCategories(IFormFile pdfFile)
    {
        if (pdfFile == null || pdfFile.Length == 0)
        {
            return BadRequest(new { error = "Vui lòng chọn file PDF." });
        }

        if (!string.Equals(Path.GetExtension(pdfFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { error = "File phải có định dạng PDF." });
        }

        try
        {
            // Nếu đã có log đã duyệt cho file này thì ưu tiên dùng log (dữ liệu đã được chỉnh tay)
            var reviewedLog = await db.PdfScanLogs
                .AsNoTracking()
                .Where(l => l.FileName == pdfFile.FileName && l.IsReviewed)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync();

            using var stream = pdfFile.OpenReadStream();
            // Dùng phương pháp text extraction chỉ (logic cũ)
            var result = await _pdfScanService.ScanPdfWithTextExtractionOnlyAsync(stream, maxSuggestions: 5);

            // Kiểm tra và tạo thể loại mới nếu cần
            var categoriesToAdd = new List<string>();
            foreach (var newCategoryName in result.SuggestedNewCategories)
            {
                var exists = await db.Categories.AnyAsync(c => c.Name == newCategoryName);
                if (!exists)
                {
                    // Tìm CategoryGroup mặc định hoặc tạo mới
                    var defaultCategoryGroup = await db.CategoryGroups.FirstOrDefaultAsync();
                    if (defaultCategoryGroup == null)
                    {
                        // Tạo CategoryGroup mặc định nếu chưa có
                        defaultCategoryGroup = new CategoryGroup
                        {
                            Name = "Chung",
                            IconClass = "fas fa-book"
                        };
                        db.CategoryGroups.Add(defaultCategoryGroup);
                        await db.SaveChangesAsync();
                    }

                    var newCategory = new Category
                    {
                        Name = newCategoryName,
                        Description = $"Thể loại được đề xuất tự động từ PDF",
                        CategoryGroupId = defaultCategoryGroup.CategoryGroupId
                    };
                    db.Categories.Add(newCategory);
                    categoriesToAdd.Add(newCategoryName);
                }
            }

            // Kiểm tra và tạo tác giả mới nếu cần
            var authorCreated = false;
            if (!string.IsNullOrWhiteSpace(result.Author))
            {
                var authorExists = await db.Authors.AnyAsync(a => a.Name == result.Author);
                if (!authorExists)
                {
                    var newAuthor = new Author
                    {
                        Name = result.Author,
                        Bio = "Tác giả được đề xuất tự động từ PDF"
                    };
                    db.Authors.Add(newAuthor);
                    await db.SaveChangesAsync();
                    authorCreated = true;
                }
            }

            // Kiểm tra và tạo nhà xuất bản mới nếu cần
            var publisherCreated = false;
            if (!string.IsNullOrWhiteSpace(result.Publisher))
            {
                var publisherExists = await db.Publishers.AnyAsync(p => p.Name == result.Publisher);
                if (!publisherExists)
                {
                    var newPublisher = new Publisher
                    {
                        Name = result.Publisher,
                        Address = ""
                    };
                    db.Publishers.Add(newPublisher);
                    await db.SaveChangesAsync();
                    publisherCreated = true;
                }
            }

            if (categoriesToAdd.Any())
            {
                await db.SaveChangesAsync();
            }

            // Kết hợp thể loại hiện có và thể loại mới
            var allSuggestedCategories = result.SuggestedExistingCategories
                .Concat(categoriesToAdd)
                .Distinct()
                .ToList();

            // Nếu có log đã duyệt thì dùng dữ liệu đã chỉnh để "học" lại
            if (reviewedLog != null)
            {
                if (!string.IsNullOrWhiteSpace(reviewedLog.Title))
                    result.Title = reviewedLog.Title;
                if (!string.IsNullOrWhiteSpace(reviewedLog.Author))
                    result.Author = reviewedLog.Author;
                if (!string.IsNullOrWhiteSpace(reviewedLog.Publisher))
                    result.Publisher = reviewedLog.Publisher;
                if (reviewedLog.PublicationYear.HasValue)
                    result.PublicationYear = reviewedLog.PublicationYear;

                if (!string.IsNullOrWhiteSpace(reviewedLog.SuggestedCategories))
                {
                    var correctedCats = reviewedLog.SuggestedCategories
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(c => c.Trim())
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .ToList();
                    if (correctedCats.Any())
                        allSuggestedCategories = correctedCats;
                }
            }

            // Ghi log dữ liệu quét PDF để admin có thể soát lại
            var preview = result.ExtractedText;
            if (!string.IsNullOrEmpty(preview) && preview.Length > 800)
            {
                preview = preview.Substring(0, 800) + "...";
            }

            var log = new PdfScanLog
            {
                FileName = pdfFile.FileName,
                Title = result.Title,
                Author = result.Author,
                Publisher = result.Publisher,
                PublicationYear = result.PublicationYear,
                SuggestedCategories = string.Join(", ", allSuggestedCategories),
                ExtractedTextPreview = preview,
                CreatedAt = DateTime.UtcNow,
                IsReviewed = reviewedLog != null // nếu đã có bản chuẩn thì đánh dấu luôn
            };
            db.PdfScanLogs.Add(log);
            await db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                suggestedCategories = allSuggestedCategories,
                newCategoriesCreated = categoriesToAdd,
                title = result.Title,
                author = result.Author,
                publisher = result.Publisher,
                publicationYear = result.PublicationYear,
                authorCreated = authorCreated,
                publisherCreated = publisherCreated,
                previewText = result.ExtractedText
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Lỗi khi quét PDF: {ex.Message}" });
        }
    }

    /// <summary>
    /// API endpoint để scan PDF bằng OCR - chỉ trả về text, không tự động điền thông tin
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ScanPdfWithOcr(IFormFile pdfFile)
    {
        if (pdfFile == null || pdfFile.Length == 0)
        {
            return BadRequest(new { error = "Vui lòng chọn file PDF." });
        }

        if (!string.Equals(Path.GetExtension(pdfFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { error = "File phải có định dạng PDF." });
        }

        try
        {
            using var stream = pdfFile.OpenReadStream();
            // Chỉ dùng OCR, không tự động điền thông tin
            var result = await _pdfScanService.ScanPdfWithOcrOnlyAsync(stream, maxSuggestions: 5);

            // Kiểm tra xem có text được OCR không
            if (string.IsNullOrWhiteSpace(result.ExtractedText))
            {
                return Ok(new
                {
                    success = false,
                    error = "Không thể đọc được text từ PDF bằng OCR. Có thể PDF là file scanned với chất lượng thấp hoặc không có text.",
                    suggestedCategories = new List<string>(),
                    newCategories = new List<string>(),
                    previewText = "",
                    metadata = new
                    {
                        title = "",
                        author = "",
                        publisher = "",
                        publicationYear = (int?)null
                    }
                });
            }

            // Ghi log dữ liệu quét PDF
            var preview = result.ExtractedText;
            if (!string.IsNullOrEmpty(preview) && preview.Length > 800)
            {
                preview = preview.Substring(0, 800) + "...";
            }

            var log = new PdfScanLog
            {
                FileName = pdfFile.FileName,
                Title = result.Title,
                Author = result.Author,
                Publisher = result.Publisher,
                PublicationYear = result.PublicationYear,
                SuggestedCategories = string.Join(", ", result.SuggestedExistingCategories.Concat(result.SuggestedNewCategories)),
                ExtractedTextPreview = preview,
                CreatedAt = DateTime.UtcNow,
                IsReviewed = false
            };
            db.PdfScanLogs.Add(log);
            await db.SaveChangesAsync();

            // Tạo mô tả từ text đã OCR (lấy 500 ký tự đầu, làm sạch)
            var description = string.Empty;
            if (!string.IsNullOrWhiteSpace(result.ExtractedText))
            {
                var descText = result.ExtractedText;
                // Loại bỏ các dòng không cần thiết ở đầu (watermark, header, etc.)
                var lines = descText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Where(l => !string.IsNullOrWhiteSpace(l))
                    .Where(l => {
                        var upper = l.ToUpper().Trim();
                        return !upper.Contains("PUBLISHER") && 
                               !upper.Contains("CALIBRE") &&
                               !upper.Contains("EBOOK") &&
                               !upper.Contains("COPYRIGHT") &&
                               l.Trim().Length > 10;
                    })
                    .Take(10)
                    .ToList();
                
                if (lines.Any())
                {
                    description = string.Join(" ", lines);
                    if (description.Length > 500)
                    {
                        description = description.Substring(0, 497) + "...";
                    }
                }
                else
                {
                    // Fallback: lấy 500 ký tự đầu
                    description = descText.Length > 500 ? descText.Substring(0, 497) + "..." : descText;
                }
            }

            // Chỉ trả về text và thể loại đề xuất, KHÔNG tự động điền
            return Ok(new
            {
                success = true,
                suggestedCategories = result.SuggestedExistingCategories ?? new List<string>(),
                newCategories = result.SuggestedNewCategories ?? new List<string>(),
                previewText = result.ExtractedText ?? "",
                description = description, // Thêm mô tả
                // Trả về metadata nhưng không tự động điền
                metadata = new
                {
                    title = result.Title ?? "",
                    author = result.Author ?? "",
                    publisher = result.Publisher ?? "",
                    publicationYear = result.PublicationYear
                },
                message = "Quét OCR hoàn tất. Vui lòng kiểm tra và điền thông tin thủ công.",
                textLength = result.ExtractedText?.Length ?? 0
            });
        }
        catch (Exception ex)
        {
            // Log chi tiết lỗi
            System.Diagnostics.Debug.WriteLine($"OCR Error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"OCR StackTrace: {ex.StackTrace}");
            
            return StatusCode(500, new 
            { 
                success = false,
                error = $"Lỗi khi quét PDF bằng OCR: {ex.Message}",
                innerError = ex.InnerException?.Message
            });
        }
    }

    [HttpGet]
    public IActionResult BatchUploadPdfs()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> BatchUploadPdfs(List<IFormFile> pdfFiles)
    {
        if (pdfFiles == null || pdfFiles.Count == 0)
        {
            TempData["SuccessMessage"] = "Vui lòng chọn ít nhất một file PDF.";
            return RedirectToAction(nameof(BatchUploadPdfs));
        }

        int successCount = 0;
        foreach (var pdfFile in pdfFiles)
        {
            if (pdfFile == null || pdfFile.Length == 0) continue;
            if (!string.Equals(Path.GetExtension(pdfFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase)) continue;

            try
            {
                // Với batch, nếu có log đã duyệt thì ưu tiên dùng, không cần scan lại nặng
                var reviewedLog = await db.PdfScanLogs
                    .AsNoTracking()
                    .Where(l => l.FileName == pdfFile.FileName && l.IsReviewed)
                    .OrderByDescending(l => l.CreatedAt)
                    .FirstOrDefaultAsync();

                using var stream = pdfFile.OpenReadStream();
                var result = await _pdfScanService.ScanPdfAndExtractAllAsync(stream, maxSuggestions: 5);

                var allSuggestedCategories = result.SuggestedExistingCategories
                    .Concat(result.SuggestedNewCategories)
                    .Distinct()
                    .ToList();

                if (reviewedLog != null)
                {
                    if (!string.IsNullOrWhiteSpace(reviewedLog.Title))
                        result.Title = reviewedLog.Title;
                    if (!string.IsNullOrWhiteSpace(reviewedLog.Author))
                        result.Author = reviewedLog.Author;
                    if (!string.IsNullOrWhiteSpace(reviewedLog.Publisher))
                        result.Publisher = reviewedLog.Publisher;
                    if (reviewedLog.PublicationYear.HasValue)
                        result.PublicationYear = reviewedLog.PublicationYear;

                    if (!string.IsNullOrWhiteSpace(reviewedLog.SuggestedCategories))
                    {
                        var correctedCats = reviewedLog.SuggestedCategories
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(c => c.Trim())
                            .Where(c => !string.IsNullOrWhiteSpace(c))
                            .ToList();
                        if (correctedCats.Any())
                            allSuggestedCategories = correctedCats;
                    }
                }

                var preview = result.ExtractedText;
                if (!string.IsNullOrEmpty(preview) && preview.Length > 800)
                {
                    preview = preview.Substring(0, 800) + "...";
                }

                var log = new PdfScanLog
                {
                    FileName = pdfFile.FileName,
                    Title = result.Title,
                    Author = result.Author,
                    Publisher = result.Publisher,
                    PublicationYear = result.PublicationYear,
                    SuggestedCategories = string.Join(", ", allSuggestedCategories),
                    ExtractedTextPreview = preview,
                    CreatedAt = DateTime.UtcNow,
                    IsReviewed = reviewedLog != null
                };
                db.PdfScanLogs.Add(log);
                successCount++;
            }
            catch
            {
                // bỏ qua file lỗi, tiếp tục file khác
            }
        }

        if (successCount > 0)
        {
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã quét {successCount} file PDF, vui lòng kiểm tra trong Log quét PDF.";
            return RedirectToAction("Index", new { module = "pdfscanlog" });
        }

        TempData["SuccessMessage"] = "Không quét được file PDF nào. Vui lòng kiểm tra lại.";
        return RedirectToAction(nameof(BatchUploadPdfs));
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePdfScanLog(PdfScanLog model)
    {
        var log = await db.PdfScanLogs.FindAsync(model.PdfScanLogId);
        if (log == null) return NotFound();

        log.Title = model.Title;
        log.Author = model.Author;
        log.Publisher = model.Publisher;
        log.PublicationYear = model.PublicationYear;
        log.SuggestedCategories = model.SuggestedCategories ?? string.Empty;
        log.IsReviewed = true;

        await db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật log quét PDF.";
        return RedirectToAction("Index", new { module = "pdfscanlog" });
    }

    [HttpPost]
    public async Task<IActionResult> MarkPdfScanReviewed(int id)
    {
        var log = await db.PdfScanLogs.FindAsync(id);
        if (log != null)
        {
            log.IsReviewed = true;
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã đánh dấu log là đã xem.";
        }
        return RedirectToAction("Index", new { module = "pdfscanlog" });
    }

    [HttpPost]
    public async Task<IActionResult> DeletePdfScanLog(int id)
    {
        var log = await db.PdfScanLogs.FindAsync(id);
        if (log != null)
        {
            db.PdfScanLogs.Remove(log);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa log quét PDF.";
        }
        return RedirectToAction("Index", new { module = "pdfscanlog" });
    }

    /// <summary>
    /// API endpoint để lấy danh sách thể loại dưới dạng JSON
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCategoriesJson()
    {
        var categories = await db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { value = c.Name, text = c.Name })
            .ToListAsync();

        return Json(categories);
    }

    /// <summary>
    /// API endpoint để lấy danh sách tác giả dưới dạng JSON
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAuthorsJson()
    {
        var authors = await db.Authors
            .OrderBy(a => a.Name)
            .Select(a => new { value = a.Name, text = a.Name })
            .ToListAsync();

        return Json(authors);
    }

    /// <summary>
    /// API endpoint để lấy danh sách nhà xuất bản dưới dạng JSON
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPublishersJson()
    {
        var publishers = await db.Publishers
            .OrderBy(p => p.Name)
            .Select(p => new { value = p.Name, text = p.Name })
            .ToListAsync();

        return Json(publishers);
    }
    #endregion
}
