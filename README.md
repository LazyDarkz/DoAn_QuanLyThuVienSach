# 📚 Hệ Thống Quản Lý Thư Viện Sách Điện Tử

Một ứng dụng web hiện đại được xây dựng bằng ASP.NET Core 9.0 để quản lý thư viện sách điện tử với tính năng OCR thông minh và tích hợp AI.

## 🌟 Tính Năng Nổi Bật

### 📖 Quản Lý Thư Viện
- **Quản lý sách**: Thêm, sửa, xóa, tìm kiếm sách điện tử
- **Đa phương tiện**: Hỗ trợ PDF, hình ảnh bìa sách
- **Phân loại**: Hệ thống thể loại đa cấp (Category, CategoryGroup)
- **Tác giả & NXB**: Quản lý thông tin tác giả và nhà xuất bản
- **Thống kê**: Dashboard với biểu đồ trực quan

### 👤 Quản Lý Người Dùng
- **Phân quyền**: Hệ thống vai trò (Admin, Member)
- **Đăng ký/Đăng nhập**: Xác thực người dùng an toàn
- **Hồ sơ cá nhân**: Quản lý thông tin, avatar
- **Lịch sử hoạt động**: Theo dõi sách đã đọc, yêu thích

### 🔍 Tìm Kiếm & Lọc
- **Tìm kiếm toàn văn**: Tìm kiếm theo tiêu đề, tác giả, mô tả
- **Lọc nâng cao**: Lọc theo thể loại, tác giả, năm xuất bản
- **Phân trang**: Hiển thị danh sách với phân trang hiệu quả

### 🤖 Tích Hợp AI & OCR
- **OCR thông minh**: Quét PDF để trích xuất văn bản bằng Tesseract
- **Hỗ trợ đa ngôn ngữ**: Tiếng Việt và tiếng Anh
- **AI Enhancement**: Tích hợp OpenAI, Google Vision, Azure Vision
- **Auto-categorization**: Gợi ý thể loại tự động dựa trên nội dung
- **Metadata extraction**: Trích xuất tự động tiêu đề, tác giả, NXB

### 📝 Tương Tác Xã Hội
- **Đánh giá sách**: Hệ thống review 5 sao
- **Bình luận**: Thảo luận về sách
- **Yêu thích**: Lưu sách yêu thích
- **Thông báo**: Hệ thống thông báo thời gian thực

## 🛠️ Công Nghệ Sử Dụng

### Backend
- **.NET 9.0**: Framework mới nhất từ Microsoft
- **ASP.NET Core MVC**: Architecture pattern
- **Entity Framework Core 9.0**: ORM cho database
- **SQL Server**: Hệ quản trị cơ sở dữ liệu

### Frontend
- **Bootstrap 5**: Framework CSS responsive
- **JavaScript**: Tương tác phía client
- **Razor Views**: Template engine
- **Font Awesome**: Icons library

### AI & OCR
- **Tesseract OCR 5.2**: Engine nhận dạng ký tự quang học
- **UglyToad.PdfPig**: Xử lý PDF documents
- **Docnet.Core**: Render PDF sang ảnh
- **OpenAI API**: GPT cho text enhancement
- **Google Cloud Vision**: OCR chất lượng cao
- **Azure Computer Vision**: OCR với hỗ trợ tiếng Việt

### Other Libraries
- **X.PagedList**: Phân trang cho danh sách
- **System.Drawing.Common**: Xử lý hình ảnh

## 🏗️ Kiến Trúc Hệ Thống

```
DoAn_QuanLyThuVienSach/
├── Controllers/          # API Controllers
│   ├── AdminController.cs
│   ├── AccountController.cs
│   ├── TrangChuController.cs
│   └── ...
├── Models/              # Data Models
│   ├── Book.cs
│   ├── Member.cs
│   ├── Category.cs
│   └── ...
├── Services/            # Business Logic
│   ├── PdfScanService.cs
│   └── AiEnhancementService.cs
├── Views/               # Razor Views
│   ├── Admin/
│   ├── Account/
│   └── Shared/
├── Data/               # Database Context
├── ViewModels/         # View Models
├── wwwroot/           # Static files
└── Migrations/        # Database migrations
```

## 🚀 Cài Đặt & Chạy

### Yêu Cầu
- .NET 9.0 SDK
- SQL Server 2019+ hoặc SQL Server Express
- Visual Studio 2022 hoặc VS Code

### Các Bước Thực Hiện

1. **Clone repository**
   ```bash
   git clone <repository-url>
   cd DoAn_QuanLyThuVienSach
   ```

2. **Cấu hình database**
   - Mở file `appsettings.json`
   - Cập nhật connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=QuanLyTV;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Cài đặt Tesseract OCR**
   - Download Tesseract từ: https://github.com/UB-Mannheim/tesseract/wiki
   - Thêm Tesseract vào PATH
   - Download language data:
     - `vie.traineddata` (Tiếng Việt)
     - `eng.traineddata` (Tiếng Anh)
   - Đặt vào thư mục `tessdata/`

4. **Restore dependencies**
   ```bash
   dotnet restore
   ```

5. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

6. **Chạy ứng dụng**
   ```bash
   dotnet run
   ```

7. **Truy cập ứng dụng**
   - URL: `https://localhost:7xxx`
   - Admin mặc định: (tạo trong database seeding)

## 🔧 Cấu Hình AI (Tùy Chọn)

### OpenAI GPT
```json
{
  "OpenAI": {
    "ApiKey": "sk-your-api-key-here",
    "Enabled": true
  }
}
```

### Google Cloud Vision
```json
{
  "GoogleCloudVision": {
    "ApiKey": "your-api-key-here",
    "Enabled": true
  }
}
```

### Azure Computer Vision
```json
{
  "AzureVision": {
    "Endpoint": "https://your-region.api.cognitive.microsoft.com",
    "ApiKey": "your-api-key-here",
    "Enabled": true
  }
}
```

## 📊 Database Schema

### Các Bảng Chính
- **Books**: Thông tin sách
- **Members**: Thông tin người dùng
- **Authors**: Tác giả
- **Categories**: Thể loại
- **Publishers**: Nhà xuất bản
- **Loans**: Mượn/trả sách
- **Reviews**: Đánh giá sách
- **Favorites**: Sách yêu thích
- **Notifications**: Thông báo
- **PdfScanLogs**: Log quét PDF

### Mối Quan Hệ
- Books ↔ Authors (Many-to-Many qua BookAuthors)
- Books ↔ Categories (Many-to-Many qua BookCategories)
- Books → Publishers (Many-to-One)
- Members → Roles (Many-to-One)
- Books → Reviews (One-to-Many)

## 🎯 Tính Năng OCR

### Quy Trình OCR
1. **Kiểm tra PDF**: Xác định PDF có searchable text không
2. **Text Extraction**: Đọc text trực tiếp từ PDF
3. **OCR Processing**: Render PDF sang ảnh và quét bằng Tesseract
4. **AI Enhancement**: Dùng AI để làm sạch và extract metadata
5. **Categorization**: Gợi ý thể loại tự động

### Metadata Extraction
- **Tiêu đề**: Trích xuất từ PDF metadata và text
- **Tác giả**: Nhận dạng từ patterns và AI
- **Nhà xuất bản**: Trích xuất từ text và metadata
- **Năm xuất bản**: Tìm từ text và PDF info
- **Thể loại**: Gợi ý dựa trên keywords và nội dung

## 🔒 Bảo Mật

- **Authentication**: Cookie-based authentication
- **Authorization**: Role-based access control
- **Session Management**: Timeout 30 phút
- **Input Validation**: Anti-XSS protection
- **File Upload**: Kiểm soát loại file và kích thước
- **SQL Injection**: Entity Framework protection

## 📈 Performance

- **Caching**: Session-based caching
- **Pagination**: X.PagedList cho large datasets
- **Async Processing**: Async/await cho I/O operations
- **Image Optimization**: Compressed images
- **Database Indexing**: Optimized queries

## 🧪 Testing

### Manual Testing
1. **OCR Testing**: Upload PDF scanned và test OCR
2. **AI Testing**: Test với các AI services
3. **Performance Testing**: Test với large datasets
4. **Security Testing**: Test authentication và authorization

### Test Cases
- Upload PDF không có text
- Upload PDF có searchable text
- Test AI enhancement với/không API keys
- Test multi-language OCR
- Test large file upload

## 🚀 Deployment

### Development
```bash
dotnet run --environment Development
```

### Production
```bash
dotnet publish -c Release
dotnet run --environment Production
```

### Docker (Optional)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY . .
EXPOSE 80
ENTRYPOINT ["dotnet", "DoAn_QuanLyThuVienSach.dll"]
```

## 🤝 Đóng Góp

1. Fork project
2. Tạo feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## 📝 License

This project is licensed under the MIT License.

## 📞 Liên Hệ

- Email: [your-email@example.com]
- Project Link: [repository-url]

## 🙏 Lời Cảm Ơn

- Tesseract OCR team
- Microsoft .NET team
- OpenAI team
- Google Cloud team
- Azure team

---

**Note**: Đây là project học tập, phát triển với mục đích nghiên cứu và học hỏi về .NET Core, OCR và AI integration.
