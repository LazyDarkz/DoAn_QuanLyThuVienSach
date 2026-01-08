using DoAn_QuanLyThuVienSach.Models;
using Microsoft.EntityFrameworkCore;

namespace DoAn_QuanLyThuVienSach.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        
        public DbSet<Author> Authors { get; set; }
        
        public DbSet<BookAuthor> BookAuthors { get; set; }
       
        public DbSet<Category> Categories { get; set; }
        
        public DbSet<BookCategory> BookCategories { get; set; }
       
        public DbSet<Publisher> Publishers { get; set; }
        
        public DbSet<Member> Members { get; set; }
        
        public DbSet<Role> Roles { get; set; }
       
        public DbSet<Loan> Loans { get; set; }

        public DbSet<CategoryGroup> CategoryGroups { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<ReviewLike> ReviewLikes { get; set; }

        public DbSet<ReviewReply> ReviewReplies { get; set; }

        public DbSet<ReviewReport> ReviewReports { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<PdfScanLog> PdfScanLogs { get; set; }

        public DataContext (DbContextOptions<DataContext> options) : base (options) { }

        public DataContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Chỉ sử dụng OnConfiguring nếu chưa có options từ dependency injection
            // Khi dùng với DI, options đã được cấu hình trong Program.cs
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback connection string nếu không có DI (chỉ dùng cho migration manual)
                optionsBuilder.UseSqlServer("Server=DESKTOP-ITVKNOS;Database=QuanLyTV;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // composite key cho BookAuthor
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(ba => ba.BookId);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId);

            // composite key cho BookCategory
            modelBuilder.Entity<BookCategory>()
                .HasKey(bc => new { bc.BookId, bc.CategoryId });

            modelBuilder.Entity<BookCategory>()
                .HasOne(bc => bc.Book)
                .WithMany(b => b.BookCategories)
                .HasForeignKey(bc => bc.BookId);

            modelBuilder.Entity<BookCategory>()
                .HasOne(bc => bc.Category)
                .WithMany(c => c.BookCategories)
                .HasForeignKey(bc => bc.CategoryId);

            // Book - Publisher (N:1)
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Publisher)
                .WithMany(p => p.Books)
                .HasForeignKey(b => b.PublisherId)
                .OnDelete(DeleteBehavior.Restrict); // tránh xóa publisher làm mất sách

            // Member - Role (N:1)
            modelBuilder.Entity<Member>()
                .HasOne(m => m.Role)
                .WithMany(r => r.Members)
                .HasForeignKey(m => m.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Loan - Book, Loan - Member
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
            .HasOne(c => c.CategoryGroup)
            .WithMany(g => g.Categories)
            .HasForeignKey(c => c.CategoryGroupId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Member)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.BookId, r.MemberId })
                .IsUnique();

            modelBuilder.Entity<ReviewLike>()
                .HasOne(rl => rl.Review)
                .WithMany(r => r.Likes)
                .HasForeignKey(rl => rl.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReviewLike>()
                .HasOne(rl => rl.Member)
                .WithMany(m => m.ReviewLikes)
                .HasForeignKey(rl => rl.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReviewLike>()
                .HasIndex(rl => new { rl.ReviewId, rl.MemberId })
                .IsUnique();

            modelBuilder.Entity<ReviewReply>()
                .HasOne(rr => rr.Review)
                .WithMany(r => r.Replies)
                .HasForeignKey(rr => rr.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReviewReply>()
                .HasOne(rr => rr.Member)
                .WithMany(m => m.ReviewReplies)
                .HasForeignKey(rr => rr.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReviewReport>()
                .HasOne(rr => rr.Review)
                .WithMany(r => r.Reports)
                .HasForeignKey(rr => rr.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReviewReport>()
                .HasOne(rr => rr.Member)
                .WithMany(m => m.ReviewReports)
                .HasForeignKey(rr => rr.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Book)
                .WithMany(b => b.Favorites)
                .HasForeignKey(f => f.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Member)
                .WithMany(m => m.Favorites)
                .HasForeignKey(f => f.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.BookId, f.MemberId })
                .IsUnique();

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Member)
                .WithMany(m => m.Notifications)
                .HasForeignKey(n => n.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Book)
                .WithMany(b => b.Notifications)
                .HasForeignKey(n => n.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // =============================
            // 🚀 Seed dữ liệu mặc định
            // =============================

            // Thêm dữ liệu bảng Role
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Member" }
            );

            // Thêm tài khoản admin mặc định
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    MemberId = 1,
                    Name = "Admin",
                    Email = "admin@example.com",
                    PhoneNumber = "0900000001",
                    Password = "123456", // 123456
                    Address = "123 Main St, Admin City",
                    DateCreated = new DateTime(2025, 1, 1),
                    RoleId = 1
                }
            );

            // Thêm dữ liệu CategoryGroups
            modelBuilder.Entity<CategoryGroup>().HasData(
                new CategoryGroup { CategoryGroupId = 1, Name = "Văn học - Nghệ thuật", IconClass = "fas fa-book-reader" },
                new CategoryGroup { CategoryGroupId = 2, Name = "Khoa học - Công nghệ", IconClass = "fas fa-flask" },
                new CategoryGroup { CategoryGroupId = 3, Name = "Kinh tế - Xã hội", IconClass = "fas fa-chart-line" },
                new CategoryGroup { CategoryGroupId = 4, Name = "Giáo dục - Tham khảo", IconClass = "fas fa-graduation-cap" },
                new CategoryGroup { CategoryGroupId = 5, Name = "Sức khỏe - Đời sống", IconClass = "fas fa-heart" },
                new CategoryGroup { CategoryGroupId = 6, Name = "Thể thao - Giải trí", IconClass = "fas fa-running" },
                new CategoryGroup { CategoryGroupId = 7, Name = "Chung", IconClass = "fas fa-book" }
            );

            // Thêm dữ liệu Categories
            modelBuilder.Entity<Category>().HasData(
                // Văn học - Nghệ thuật (CategoryGroupId = 1)
                new Category { CategoryId = 1, Name = "Tiểu thuyết", Description = "Các tác phẩm tiểu thuyết văn học", CategoryGroupId = 1 },
                new Category { CategoryId = 2, Name = "Truyện ngắn", Description = "Tuyển tập truyện ngắn", CategoryGroupId = 1 },
                new Category { CategoryId = 3, Name = "Thơ ca", Description = "Tuyển tập thơ và thơ ca", CategoryGroupId = 1 },
                new Category { CategoryId = 4, Name = "Văn học cổ điển", Description = "Các tác phẩm văn học cổ điển", CategoryGroupId = 1 },
                new Category { CategoryId = 5, Name = "Văn học hiện đại", Description = "Văn học đương đại và hiện đại", CategoryGroupId = 1 },
                new Category { CategoryId = 6, Name = "Nghệ thuật", Description = "Sách về nghệ thuật và hội họa", CategoryGroupId = 1 },
                new Category { CategoryId = 7, Name = "Âm nhạc", Description = "Sách về âm nhạc và nhạc lý", CategoryGroupId = 1 },
                new Category { CategoryId = 8, Name = "Điện ảnh", Description = "Sách về điện ảnh và phim ảnh", CategoryGroupId = 1 },

                // Khoa học - Công nghệ (CategoryGroupId = 2)
                new Category { CategoryId = 9, Name = "Khoa học tự nhiên", Description = "Sách về khoa học tự nhiên", CategoryGroupId = 2 },
                new Category { CategoryId = 10, Name = "Vật lý", Description = "Sách về vật lý học", CategoryGroupId = 2 },
                new Category { CategoryId = 11, Name = "Hóa học", Description = "Sách về hóa học", CategoryGroupId = 2 },
                new Category { CategoryId = 12, Name = "Sinh học", Description = "Sách về sinh học", CategoryGroupId = 2 },
                new Category { CategoryId = 13, Name = "Công nghệ thông tin", Description = "Sách về công nghệ thông tin và lập trình", CategoryGroupId = 2 },
                new Category { CategoryId = 14, Name = "Kỹ thuật", Description = "Sách về kỹ thuật và công nghệ", CategoryGroupId = 2 },
                new Category { CategoryId = 15, Name = "Toán học", Description = "Sách về toán học", CategoryGroupId = 2 },
                new Category { CategoryId = 16, Name = "Thiên văn học", Description = "Sách về thiên văn và vũ trụ", CategoryGroupId = 2 },

                // Kinh tế - Xã hội (CategoryGroupId = 3)
                new Category { CategoryId = 17, Name = "Kinh tế", Description = "Sách về kinh tế học", CategoryGroupId = 3 },
                new Category { CategoryId = 18, Name = "Tài chính", Description = "Sách về tài chính và đầu tư", CategoryGroupId = 3 },
                new Category { CategoryId = 19, Name = "Kinh doanh", Description = "Sách về kinh doanh và quản trị", CategoryGroupId = 3 },
                new Category { CategoryId = 20, Name = "Marketing", Description = "Sách về marketing và quảng cáo", CategoryGroupId = 3 },
                new Category { CategoryId = 21, Name = "Lịch sử", Description = "Sách về lịch sử", CategoryGroupId = 3 },
                new Category { CategoryId = 22, Name = "Địa lý", Description = "Sách về địa lý", CategoryGroupId = 3 },
                new Category { CategoryId = 23, Name = "Chính trị", Description = "Sách về chính trị", CategoryGroupId = 3 },
                new Category { CategoryId = 24, Name = "Xã hội học", Description = "Sách về xã hội học", CategoryGroupId = 3 },
                new Category { CategoryId = 25, Name = "Triết học", Description = "Sách về triết học", CategoryGroupId = 3 },

                // Giáo dục - Tham khảo (CategoryGroupId = 4)
                new Category { CategoryId = 26, Name = "Giáo dục", Description = "Sách giáo dục và giảng dạy", CategoryGroupId = 4 },
                new Category { CategoryId = 27, Name = "Sách giáo khoa", Description = "Sách giáo khoa các cấp", CategoryGroupId = 4 },
                new Category { CategoryId = 28, Name = "Từ điển", Description = "Từ điển và tra cứu", CategoryGroupId = 4 },
                new Category { CategoryId = 29, Name = "Bách khoa toàn thư", Description = "Bách khoa toàn thư", CategoryGroupId = 4 },
                new Category { CategoryId = 30, Name = "Sách tham khảo", Description = "Sách tham khảo học tập", CategoryGroupId = 4 },
                new Category { CategoryId = 31, Name = "Ngoại ngữ", Description = "Sách học ngoại ngữ", CategoryGroupId = 4 },
                new Category { CategoryId = 32, Name = "Kỹ năng sống", Description = "Sách về kỹ năng sống", CategoryGroupId = 4 },

                // Sức khỏe - Đời sống (CategoryGroupId = 5)
                new Category { CategoryId = 33, Name = "Y học", Description = "Sách về y học và sức khỏe", CategoryGroupId = 5 },
                new Category { CategoryId = 34, Name = "Sức khỏe", Description = "Sách về sức khỏe và dinh dưỡng", CategoryGroupId = 5 },
                new Category { CategoryId = 35, Name = "Tâm lý học", Description = "Sách về tâm lý học", CategoryGroupId = 5 },
                new Category { CategoryId = 36, Name = "Nấu ăn", Description = "Sách về nấu ăn và ẩm thực", CategoryGroupId = 5 },
                new Category { CategoryId = 37, Name = "Làm đẹp", Description = "Sách về làm đẹp và thời trang", CategoryGroupId = 5 },
                new Category { CategoryId = 38, Name = "Nuôi dạy con", Description = "Sách về nuôi dạy con cái", CategoryGroupId = 5 },
                new Category { CategoryId = 39, Name = "Phong thủy", Description = "Sách về phong thủy", CategoryGroupId = 5 },

                // Thể thao - Giải trí (CategoryGroupId = 6)
                new Category { CategoryId = 40, Name = "Thể thao", Description = "Sách về thể thao", CategoryGroupId = 6 },
                new Category { CategoryId = 41, Name = "Du lịch", Description = "Sách về du lịch và khám phá", CategoryGroupId = 6 },
                new Category { CategoryId = 42, Name = "Trò chơi", Description = "Sách về trò chơi và giải trí", CategoryGroupId = 6 },
                new Category { CategoryId = 43, Name = "Truyện tranh", Description = "Truyện tranh và manga", CategoryGroupId = 6 },
                new Category { CategoryId = 44, Name = "Tự truyện", Description = "Tự truyện và hồi ký", CategoryGroupId = 6 },
                new Category { CategoryId = 45, Name = "Tiểu sử", Description = "Tiểu sử danh nhân", CategoryGroupId = 6 },

                // Chung (CategoryGroupId = 7)
                new Category { CategoryId = 46, Name = "Tôn giáo", Description = "Sách về tôn giáo và tín ngưỡng", CategoryGroupId = 7 },
                new Category { CategoryId = 47, Name = "Tâm linh", Description = "Sách về tâm linh", CategoryGroupId = 7 },
                new Category { CategoryId = 48, Name = "Văn hóa", Description = "Sách về văn hóa", CategoryGroupId = 7 },
                new Category { CategoryId = 49, Name = "Pháp luật", Description = "Sách về pháp luật", CategoryGroupId = 7 },
                new Category { CategoryId = 50, Name = "Khác", Description = "Các thể loại khác", CategoryGroupId = 7 }
            );

            base.OnModelCreating(modelBuilder);
        }

    }
}