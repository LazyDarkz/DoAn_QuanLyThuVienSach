using DoAn_QuanLyThuVienSach.Data;
using DoAn_QuanLyThuVienSach.Models;
using Microsoft.EntityFrameworkCore;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using Docnet.Core;
using Docnet.Core.Models;
using Docnet.Core.Readers;
using Tesseract;
using System.Drawing;
using System.Drawing.Imaging;

namespace DoAn_QuanLyThuVienSach.Services
{
    public class PdfScanService
    {
        private readonly DataContext _db;
        private readonly AiEnhancementService? _aiService;
        private static readonly object _tesseractLock = new object();
        private static TesseractEngine? _tesseractEngine;

        // Từ khóa mapping cho các thể loại phổ biến
        private readonly Dictionary<string, List<string>> _categoryKeywords = new()
        {
            { "Tiểu thuyết", new List<string> { "tiểu thuyết", "novel", "fiction", "truyện", "câu chuyện", "nhân vật", "tình tiết" } },
            { "Khoa học", new List<string> { "khoa học", "science", "nghiên cứu", "thí nghiệm", "phát minh", "công nghệ", "kỹ thuật" } },
            { "Lịch sử", new List<string> { "lịch sử", "history", "quá khứ", "cổ đại", "chiến tranh", "vua chúa", "triều đại" } },
            { "Văn học", new List<string> { "văn học", "literature", "thơ", "thơ ca", "văn xuôi", "tác phẩm", "nhà văn" } },
            { "Kinh tế", new List<string> { "kinh tế", "economy", "tài chính", "đầu tư", "thị trường", "doanh nghiệp", "kinh doanh" } },
            { "Tâm lý học", new List<string> { "tâm lý", "psychology", "tâm trí", "hành vi", "cảm xúc", "nhân cách", "tâm thần" } },
            { "Y học", new List<string> { "y học", "medicine", "sức khỏe", "bệnh tật", "điều trị", "bác sĩ", "bệnh viện" } },
            { "Giáo dục", new List<string> { "giáo dục", "education", "học tập", "giảng dạy", "trường học", "sinh viên", "giáo viên" } },
            { "Nghệ thuật", new List<string> { "nghệ thuật", "art", "hội họa", "âm nhạc", "vẽ", "sáng tạo", "tác phẩm nghệ thuật" } },
            { "Triết học", new List<string> { "triết học", "philosophy", "triết lý", "suy nghĩ", "tư tưởng", "đạo đức", "luân lý" } },
            { "Công nghệ", new List<string> { "công nghệ", "technology", "máy tính", "phần mềm", "lập trình", "internet", "điện tử" } },
            { "Thể thao", new List<string> { "thể thao", "sport", "bóng đá", "bơi lội", "chạy", "thi đấu", "vận động viên" } },
            { "Du lịch", new List<string> { "du lịch", "travel", "đi du lịch", "khám phá", "địa điểm", "phong cảnh", "văn hóa" } },
            { "Nấu ăn", new List<string> { "nấu ăn", "cooking", "món ăn", "công thức", "thực phẩm", "đầu bếp", "nhà hàng" } },
            { "Tự truyện", new List<string> { "tự truyện", "autobiography", "hồi ký", "cuộc đời", "kinh nghiệm", "cá nhân" } }
        };

        public PdfScanService(DataContext db, AiEnhancementService? aiService = null)
        {
            _db = db;
            _aiService = aiService; // Optional - có thể null nếu không cấu hình
        }

        /// <summary>
        /// Khởi tạo TesseractEngine (singleton pattern để tối ưu hiệu suất)
        /// </summary>
        private static TesseractEngine GetTesseractEngine()
        {
            if (_tesseractEngine == null)
            {
                lock (_tesseractLock)
                {
                    if (_tesseractEngine == null)
                    {
                        // Tesseract data path - có thể cần điều chỉnh tùy môi trường
                        var tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
                        if (!Directory.Exists(tessDataPath))
                        {
                            // Thử tìm trong thư mục gốc hoặc thư mục con
                            tessDataPath = Path.Combine(Directory.GetCurrentDirectory(), "tessdata");
                        }

                        // Kiểm tra xem tessdata có tồn tại không
                        if (!Directory.Exists(tessDataPath))
                        {
                            throw new DirectoryNotFoundException(
                                $"Không tìm thấy thư mục tessdata. Vui lòng tải Tesseract data files và đặt vào: {tessDataPath}\n" +
                                $"Tesseract data directory not found. Please download Tesseract data files and place them in: {tessDataPath}");
                        }

                        try
                        {
                            _tesseractEngine = new TesseractEngine(tessDataPath, "vie+eng", EngineMode.Default);
                            _tesseractEngine.SetVariable("tessedit_char_whitelist", 
                                "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789ÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴĐàáảãạăằắẳẵặâầấẩẫậèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵđ.,;:!?()[]{}\"'-/\\ ");
                        }
                        catch (Exception ex)
                        {
                            throw new Exception(
                                $"Lỗi khi khởi tạo Tesseract Engine: {ex.Message}\n" +
                                $"Error initializing Tesseract Engine: {ex.Message}\n" +
                                $"Đảm bảo đã tải Tesseract data files (vie.traineddata, eng.traineddata) vào: {tessDataPath}\n" +
                                $"Ensure Tesseract data files (vie.traineddata, eng.traineddata) are downloaded to: {tessDataPath}",
                                ex);
                        }
                    }
                }
            }
            return _tesseractEngine;
        }

        /// <summary>
        /// Kiểm tra PDF có searchable text không (có thể extract text trực tiếp)
        /// </summary>
        public bool IsPdfSearchable(Stream pdfStream)
        {
            try
            {
                // Reset stream về đầu
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }
                else
                {
                    // Nếu stream không thể seek, không thể kiểm tra
                    return false;
                }

                using var document = PdfDocument.Open(pdfStream);
                
                if (document.NumberOfPages == 0)
                    return false;

                // Kiểm tra 3 trang đầu để xác định
                int pagesToCheck = Math.Min(3, document.NumberOfPages);
                int totalWords = 0;

                for (int i = 1; i <= pagesToCheck; i++)
                {
                    var page = document.GetPage(i);
                    var words = page.GetWords().ToList();
                    totalWords += words.Count;
                }

                // Nếu có ít nhất 10 từ trong 3 trang đầu, coi như searchable
                return totalWords >= 10;
            }
            catch
            {
                // Nếu có lỗi, giả định PDF không searchable và sẽ dùng OCR
                return false;
            }
        }

        /// <summary>
        /// Render PDF page thành ảnh Bitmap sử dụng Docnet.Core
        /// </summary>
        private byte[] RenderPdfPageToImage(byte[] pdfBytes, int pageIndex, double scale = 2.0)
        {
            // Sử dụng scale để tăng độ phân giải (2.0 = 200% = tốt hơn cho OCR)
            int width = (int)(1080 * scale);
            int height = (int)(1920 * scale);
            
            using var docReader = DocLib.Instance.GetDocReader(pdfBytes, new PageDimensions(width, height));
            using var pageReader = docReader.GetPageReader(pageIndex);
            
            var rawBytes = pageReader.GetImage();
            var pageWidth = pageReader.GetPageWidth();
            var pageHeight = pageReader.GetPageHeight();

            // Docnet.Core trả về raw bytes dạng BGRA (Blue, Green, Red, Alpha)
            // Cần chuyển đổi sang Bitmap
            using var bitmap = new Bitmap(pageWidth, pageHeight, PixelFormat.Format32bppArgb);
            var bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, pageWidth, pageHeight),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);

            try
            {
                // Copy raw bytes vào bitmap
                System.Runtime.InteropServices.Marshal.Copy(rawBytes, 0, bitmapData.Scan0, rawBytes.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            // Chuyển đổi sang PNG và trả về byte[]
            using var ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }

        /// <summary>
        /// OCR một ảnh sử dụng Tesseract
        /// </summary>
        private string PerformOcrOnImage(byte[] imageBytes)
        {
            try
            {
                var engine = GetTesseractEngine();
                using var img = Pix.LoadFromMemory(imageBytes);
                using var page = engine.Process(img);
                return page.GetText();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thực hiện OCR: {ex.Message} / Error performing OCR: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Extract text từ PDF sử dụng OCR (render PDF sang ảnh rồi OCR)
        /// </summary>
        public async Task<string> ExtractTextWithOcrAsync(Stream pdfStream)
        {
            try
            {
                pdfStream.Position = 0;
                
                // Đọc toàn bộ PDF vào byte array
                byte[] pdfBytes;
                using (var ms = new MemoryStream())
                {
                    await pdfStream.CopyToAsync(ms);
                    pdfBytes = ms.ToArray();
                }

                // Đếm số trang
                using var docReader = DocLib.Instance.GetDocReader(pdfBytes, new PageDimensions(1080, 1920));
                int totalPages = docReader.GetPageCount();
                
                // Chỉ OCR tối đa 10 trang đầu để tăng tốc độ
                int maxPages = Math.Min(10, totalPages);
                var textBuilder = new System.Text.StringBuilder();

                // OCR từng trang
                for (int i = 0; i < maxPages; i++)
                {
                    try
                    {
                        var imageBytes = RenderPdfPageToImage(pdfBytes, i);
                        var pageText = PerformOcrOnImage(imageBytes);
                        textBuilder.Append(pageText);
                        textBuilder.Append(" ");
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi nhưng tiếp tục với trang tiếp theo
                        System.Diagnostics.Debug.WriteLine($"Lỗi OCR trang {i + 1}: {ex.Message}");
                    }
                }

                return textBuilder.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi OCR PDF: {ex.Message} / Error OCRing PDF: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Đọc text từ file PDF (phương pháp cũ - extract text trực tiếp)
        /// </summary>
        public Task<string> ExtractTextFromPdfAsync(Stream pdfStream)
        {
            try
            {
                // Reset stream về đầu để đảm bảo đọc từ đầu
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }

                using var document = PdfDocument.Open(pdfStream);
                var textBuilder = new System.Text.StringBuilder();

                // Đọc tối đa 10 trang đầu để tăng tốc độ (thường thông tin quan trọng ở đầu)
                int maxPages = Math.Min(10, document.NumberOfPages);
                
                for (int i = 1; i <= maxPages; i++)
                {
                    var page = document.GetPage(i);
                    foreach (var word in page.GetWords())
                    {
                        textBuilder.Append(word.Text);
                        textBuilder.Append(" ");
                    }
                }

                return Task.FromResult(textBuilder.ToString());
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Lỗi khi đọc PDF: {ex.Message} / Error reading PDF: {ex.Message}", 
                    ex);
            }
        }

        /// <summary>
        /// Đề xuất thể loại dựa trên nội dung PDF
        /// </summary>
        public async Task<List<string>> SuggestCategoriesAsync(string pdfText, int maxSuggestions = 5)
        {
            if (string.IsNullOrWhiteSpace(pdfText))
                return new List<string>();

            // Lấy tất cả thể loại từ database
            var allCategories = await _db.Categories.ToListAsync();
            var categoryScores = new Dictionary<string, int>();

            // Chuyển text sang chữ thường để so sánh
            var lowerText = pdfText.ToLower();

            // Tính điểm cho mỗi thể loại dựa trên keywords
            foreach (var category in allCategories)
            {
                int score = 0;
                var categoryNameLower = category.Name.ToLower();

                // Kiểm tra tên thể loại có xuất hiện trong text không
                if (lowerText.Contains(categoryNameLower))
                {
                    score += 10;
                }

                // Kiểm tra keywords
                if (_categoryKeywords.ContainsKey(category.Name))
                {
                    foreach (var keyword in _categoryKeywords[category.Name])
                    {
                        if (lowerText.Contains(keyword.ToLower()))
                        {
                            score += 5;
                        }
                    }
                }

                // Kiểm tra từ khóa chung (tên thể loại có thể là từ khóa)
                var words = category.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    if (word.Length > 3 && lowerText.Contains(word.ToLower()))
                    {
                        score += 2;
                    }
                }

                if (score > 0)
                {
                    categoryScores[category.Name] = score;
                }
            }

            // Sắp xếp theo điểm và lấy top suggestions
            var suggestedCategories = categoryScores
                .OrderByDescending(x => x.Value)
                .Take(maxSuggestions)
                .Select(x => x.Key)
                .ToList();

            // Nếu không tìm thấy thể loại phù hợp, đề xuất thể loại mới dựa trên keywords
            if (suggestedCategories.Count == 0)
            {
                var newCategorySuggestions = SuggestNewCategories(pdfText, maxSuggestions);
                return newCategorySuggestions;
            }

            return suggestedCategories;
        }

        /// <summary>
        /// Đề xuất tên thể loại mới dựa trên nội dung
        /// </summary>
        private List<string> SuggestNewCategories(string pdfText, int maxSuggestions)
        {
            var suggestions = new List<string>();
            var lowerText = pdfText.ToLower();

            // Tìm thể loại mới dựa trên keywords
            foreach (var kvp in _categoryKeywords)
            {
                int matchCount = 0;
                foreach (var keyword in kvp.Value)
                {
                    if (lowerText.Contains(keyword.ToLower()))
                    {
                        matchCount++;
                    }
                }

                if (matchCount >= 2) // Cần ít nhất 2 keywords khớp
                {
                    suggestions.Add(kvp.Key);
                    if (suggestions.Count >= maxSuggestions)
                        break;
                }
            }

            return suggestions;
        }

        /// <summary>
        /// Extract metadata từ PDF (tiêu đề, tác giả, năm xuất bản, nhà xuất bản)
        /// </summary>
        public BookMetadata ExtractMetadata(Stream pdfStream, string fullText)
        {
            var metadata = new BookMetadata();
            
            try
            {
                // Reset stream để đọc lại metadata
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }
                else
                {
                    // Nếu stream không thể seek, chỉ dùng fullText để extract metadata
                    return ExtractMetadataFromText(fullText);
                }

                using var document = PdfDocument.Open(pdfStream);
                
                // Lấy metadata từ PDF document
                var documentInformation = document.Information;
                if (documentInformation != null)
                {
                    metadata.Title = CleanTitle(documentInformation.Title ?? string.Empty);
                    metadata.Author = CleanPersonName(documentInformation.Author ?? string.Empty);
                    var producer = documentInformation.Producer;
                    var creator = documentInformation.Creator;
                    metadata.Publisher = CleanPublisher(producer) ?? CleanPublisher(creator);
                }

                // Nếu không tìm thấy trong metadata, thử extract từ text
                if (string.IsNullOrWhiteSpace(metadata.Title))
                {
                    metadata.Title = ExtractTitleFromText(fullText);
                }

                if (string.IsNullOrWhiteSpace(metadata.Author))
                {
                    metadata.Author = ExtractAuthorFromText(fullText);
                }

                if (string.IsNullOrWhiteSpace(metadata.Publisher))
                {
                    metadata.Publisher = ExtractPublisherFromText(fullText);
                }

                if (metadata.PublicationYear == null || metadata.PublicationYear == 0)
                {
                    metadata.PublicationYear = ExtractYearFromText(fullText);
                }

                // Lấy text từ trang đầu (thường chứa thông tin quan trọng)
                if (document.NumberOfPages > 0)
                {
                    var firstPage = document.GetPage(1);
                    var firstPageText = string.Join(" ", firstPage.GetWords().Select(w => w.Text));
                    
                    if (string.IsNullOrWhiteSpace(metadata.Title))
                    {
                        metadata.Title = ExtractTitleFromText(firstPageText);
                    }
                    if (string.IsNullOrWhiteSpace(metadata.Author))
                    {
                        metadata.Author = ExtractAuthorFromText(firstPageText);
                    }
                }
            }
            catch
            {
                // Nếu không đọc được metadata từ PDF, chỉ dùng text extraction
                return ExtractMetadataFromText(fullText);
            }

            // Làm sạch lại lần cuối (loại watermark, text vô nghĩa)
            metadata.Title = CleanTitle(metadata.Title ?? string.Empty);
            metadata.Author = CleanPersonName(metadata.Author ?? string.Empty);
            metadata.Publisher = CleanPublisher(metadata.Publisher);

            return metadata;
        }

        /// <summary>
        /// Extract metadata chỉ từ text (fallback khi không đọc được từ PDF stream)
        /// </summary>
        private BookMetadata ExtractMetadataFromText(string fullText)
        {
            var metadata = new BookMetadata();
            
            metadata.Title = ExtractTitleFromText(fullText);
            metadata.Author = ExtractAuthorFromText(fullText);
            metadata.Publisher = ExtractPublisherFromText(fullText);
            metadata.PublicationYear = ExtractYearFromText(fullText);

            // Làm sạch lại lần cuối
            metadata.Title = CleanTitle(metadata.Title ?? string.Empty);
            metadata.Author = CleanPersonName(metadata.Author ?? string.Empty);
            metadata.Publisher = CleanPublisher(metadata.Publisher);

            return metadata;
        }

        /// <summary>
        /// Extract tiêu đề từ text (ưu tiên dòng in HOA, không chứa watermark / bản quyền)
        /// </summary>
        private string ExtractTitleFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Take(30) // xem rộng hơn một chút
                .ToList();

            // Các từ khoá không nên xuất hiện trong tiêu đề (mở rộng danh sách)
            var titleKeywords = new[]
            {
                "copyright", "bản quyền", "mục lục", "table of contents", "chương", "chapter",
                "www.", ".com", "sachvui", "watermark", "pdf", "scanner", "text ©", "illustrations ©",
                "biểu ghi biên mục", "trước xuất bản", "general sci", "general sciences",
                "nhà xuất bản", "nxb ", "publisher", "PUBLISHER", "calibre", "CALIBRE",
                "ebook", "EBOOK", "library", "thư viện", "khth", "tp.hcm", "cataloging",
                "michael cox", "michael tickner", "bản tiếng việt", "tiếng việt"
            };

            // 1) Ưu tiên các dòng chủ yếu là chữ HOA (thường là tiêu đề bìa)
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.Length < 8 || trimmed.Length > 120) continue;

                var lower = trimmed.ToLower();
                if (titleKeywords.Any(k => lower.Contains(k))) continue;

                if (IsMostlyUpper(trimmed))
                {
                    trimmed = System.Text.RegularExpressions.Regex.Replace(trimmed, @"^[^\w]+|[^\w]+$", "");
                    if (trimmed.Length >= 5)
                        return trimmed;
                }
            }

            // 2) Nếu không có dòng HOA, dùng heuristic cũ nhưng vẫn lọc keyword
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.Length > 10 && trimmed.Length < 200)
                {
                    var lower = trimmed.ToLower();
                    if (!titleKeywords.Any(k => lower.Contains(k)))
                    {
                        trimmed = System.Text.RegularExpressions.Regex.Replace(trimmed, @"^[^\w]+|[^\w]+$", "");
                        if (trimmed.Length > 5)
                            return trimmed;
                    }
                }
            }

            // 3) Fallback: lấy dòng đầu tiên tương đối “sạch”
            var firstLine = lines
                .Select(l => l.Trim())
                .FirstOrDefault(l => l.Length > 5 && l.Length < 200 && !titleKeywords.Any(k => l.ToLower().Contains(k)));

            return firstLine ?? string.Empty;
        }

        /// <summary>
        /// Extract tác giả từ text – chỉ chấp nhận dòng có tiền tố rõ ràng (Tác giả:, Author:, By:)
        /// </summary>
        private string ExtractAuthorFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Sử dụng regex nhiều dòng, tìm "Tác giả: ..." ở đầu dòng
            var pattern = @"(?im)^\s*(tác\s+giả|author|by|writer|nhà\s+văn)\s*[:\-]+\s*(.+)$";
            var match = System.Text.RegularExpressions.Regex.Match(text, pattern);
            if (match.Success && match.Groups.Count > 2)
            {
                var author = match.Groups[2].Value.Trim();
                if (!string.IsNullOrWhiteSpace(author))
                    return CleanPersonName(author);
            }

            return string.Empty;
        }

        /// <summary>
        /// Extract nhà xuất bản từ text – chỉ chấp nhận dòng có tiền tố rõ ràng (Nhà xuất bản:, NXB:, Publisher:)
        /// </summary>
        private string ExtractPublisherFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var pattern = @"(?im)^\s*(nhà\s+xuất\s+bản|nxb|publisher|publishing)\s*[:\-]+\s*(.+)$";
            var match = System.Text.RegularExpressions.Regex.Match(text, pattern);
            if (match.Success && match.Groups.Count > 2)
            {
                var publisher = match.Groups[2].Value.Trim();
                var cleaned = CleanPublisher(publisher);
                if (!string.IsNullOrWhiteSpace(cleaned))
                    return cleaned;
            }

            return string.Empty;
        }

        /// <summary>
        /// Extract năm xuất bản từ text
        /// </summary>
        private int? ExtractYearFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Tìm các năm hợp lệ (1900-2030)
            var yearPattern = @"\b(19\d{2}|20[0-2]\d|2030)\b";
            var matches = System.Text.RegularExpressions.Regex.Matches(text, yearPattern);
            
            var currentYear = DateTime.Now.Year;
            var validYears = matches.Cast<System.Text.RegularExpressions.Match>()
                .Select(m => int.Parse(m.Value))
                .Where(y => y >= 1900 && y <= currentYear)
                .OrderByDescending(y => y) // Lấy năm gần nhất
                .ToList();

            return validYears.FirstOrDefault();
        }

        /// <summary>
        /// Quét PDF chỉ bằng logic cũ (text extraction) - không dùng OCR
        /// </summary>
        public async Task<PdfScanResult> ScanPdfWithTextExtractionOnlyAsync(Stream pdfStream, int maxSuggestions = 5)
        {
            string text;
            
            try
            {
                // Reset stream để kiểm tra
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }
                
                // Chỉ dùng phương pháp cũ - extract text trực tiếp
                text = await ExtractTextFromPdfAsync(pdfStream);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Không thể đọc PDF bằng text extraction. / Unable to read PDF with text extraction.\n" +
                    $"Error: {ex.Message}", 
                    ex);
            }
            
            // Reset lại để extract metadata
            if (pdfStream.CanSeek)
            {
                pdfStream.Position = 0;
            }
            var metadata = ExtractMetadata(pdfStream, text);
            
            var existingCategories = await SuggestCategoriesAsync(text, maxSuggestions);
            
            // Nếu không tìm thấy thể loại hiện có, đề xuất thể loại mới
            var newCategorySuggestions = existingCategories.Count == 0 
                ? SuggestNewCategories(text, maxSuggestions) 
                : new List<string>();

            // Extract tác giả từ text nếu chưa có
            if (string.IsNullOrWhiteSpace(metadata.Author))
            {
                metadata.Author = ExtractAuthorFromText(text);
            }

            // Làm sạch tiêu đề lần cuối (tránh watermark lặp lại)
            var cleanTitle = CleanTitle(metadata.Title);

            return new PdfScanResult
            {
                ExtractedText = text.Length > 0 ? text.Substring(0, Math.Min(500, text.Length)) : string.Empty,
                SuggestedExistingCategories = existingCategories,
                SuggestedNewCategories = newCategorySuggestions,
                Title = cleanTitle,
                Author = metadata.Author,
                Publisher = metadata.Publisher,
                PublicationYear = metadata.PublicationYear,
                UsedOcr = false
            };
        }

        /// <summary>
        /// Quét PDF chỉ bằng OCR - không dùng text extraction
        /// </summary>
        public async Task<PdfScanResult> ScanPdfWithOcrOnlyAsync(Stream pdfStream, int maxSuggestions = 5)
        {
            string text = string.Empty;
            
            try
            {
                // Reset stream
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }
                
                // Chỉ dùng OCR
                text = await ExtractTextWithOcrAsync(pdfStream);
                
                // Kiểm tra xem có text được OCR không
                if (string.IsNullOrWhiteSpace(text))
                {
                    // Trả về kết quả rỗng nhưng không throw exception
                    return new PdfScanResult
                    {
                        ExtractedText = string.Empty,
                        SuggestedExistingCategories = new List<string>(),
                        SuggestedNewCategories = new List<string>(),
                        Title = string.Empty,
                        Author = string.Empty,
                        Publisher = null,
                        PublicationYear = null,
                        UsedOcr = true
                    };
                }
            }
            catch (Exception ex)
            {
                // Log chi tiết lỗi
                System.Diagnostics.Debug.WriteLine($"OCR Error in ScanPdfWithOcrOnlyAsync: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Nếu là lỗi về Tesseract data files, trả về thông báo rõ ràng hơn
                if (ex.Message.Contains("tessdata") || ex.Message.Contains("Tesseract"))
                {
                    throw new Exception(
                        $"Lỗi khởi tạo Tesseract OCR. Vui lòng đảm bảo đã tải Tesseract data files (vie.traineddata, eng.traineddata) vào thư mục tessdata.\n" +
                        $"Error initializing Tesseract OCR. Please ensure Tesseract data files are downloaded to tessdata folder.\n" +
                        $"Chi tiết: {ex.Message}",
                        ex);
                }
                
                throw new Exception(
                    $"Không thể đọc PDF bằng OCR. / Unable to read PDF with OCR.\n" +
                    $"Error: {ex.Message}\n" +
                    $"Inner Error: {ex.InnerException?.Message ?? "N/A"}", 
                    ex);
            }
            
            // Reset lại để extract metadata - thử cả từ PDF document và từ text
            BookMetadata metadata;
            if (pdfStream.CanSeek)
            {
                pdfStream.Position = 0;
                try
                {
                    // Thử đọc metadata từ PDF document trước (nếu PDF có metadata)
                    metadata = ExtractMetadata(pdfStream, text);
                }
                catch
                {
                    // Nếu không đọc được từ PDF, chỉ dùng text
                    metadata = ExtractMetadataFromText(text);
                }
            }
            else
            {
                // Nếu stream không thể seek, chỉ dùng text
                metadata = ExtractMetadataFromText(text);
            }
            
            // Cải thiện extraction từ OCR text - thử nhiều cách hơn
            if (string.IsNullOrWhiteSpace(metadata.Title) || metadata.Title.Length < 5)
            {
                // Thử extract lại từ text với nhiều cách khác nhau
                var improvedTitle = ExtractTitleFromOcrText(text);
                if (!string.IsNullOrWhiteSpace(improvedTitle) && improvedTitle.Length >= 5)
                {
                    metadata.Title = improvedTitle;
                }
            }
            
            if (string.IsNullOrWhiteSpace(metadata.Author))
            {
                // Thử extract lại tác giả với nhiều cách khác nhau
                var improvedAuthor = ExtractAuthorFromOcrText(text);
                if (!string.IsNullOrWhiteSpace(improvedAuthor))
                {
                    metadata.Author = improvedAuthor;
                }
            }
            
            if (string.IsNullOrWhiteSpace(metadata.Publisher))
            {
                // Thử extract lại nhà xuất bản với nhiều cách khác nhau
                var improvedPublisher = ExtractPublisherFromOcrText(text);
                if (!string.IsNullOrWhiteSpace(improvedPublisher))
                {
                    metadata.Publisher = improvedPublisher;
                }
            }

            // Nếu có AI service và metadata chưa đầy đủ, thử dùng AI để cải thiện
            if (_aiService != null && (string.IsNullOrWhiteSpace(metadata.Title) || 
                string.IsNullOrWhiteSpace(metadata.Author) || 
                string.IsNullOrWhiteSpace(metadata.Publisher)))
            {
                try
                {
                    var aiMetadata = await _aiService.EnhanceWithOpenAiAsync(text);
                    if (aiMetadata != null)
                    {
                        // Chỉ dùng AI metadata nếu metadata hiện tại thiếu
                        if (string.IsNullOrWhiteSpace(metadata.Title) && !string.IsNullOrWhiteSpace(aiMetadata.Title))
                        {
                            metadata.Title = aiMetadata.Title;
                        }
                        if (string.IsNullOrWhiteSpace(metadata.Author) && !string.IsNullOrWhiteSpace(aiMetadata.Author))
                        {
                            metadata.Author = aiMetadata.Author;
                        }
                        if (string.IsNullOrWhiteSpace(metadata.Publisher) && !string.IsNullOrWhiteSpace(aiMetadata.Publisher))
                        {
                            metadata.Publisher = aiMetadata.Publisher;
                        }
                        if (metadata.PublicationYear == null && aiMetadata.PublicationYear.HasValue)
                        {
                            metadata.PublicationYear = aiMetadata.PublicationYear;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log nhưng không throw - AI là optional
                    System.Diagnostics.Debug.WriteLine($"AI Enhancement Error: {ex.Message}");
                }
            }
            
            var existingCategories = await SuggestCategoriesAsync(text, maxSuggestions);
            
            // Nếu không tìm thấy thể loại hiện có, đề xuất thể loại mới
            var newCategorySuggestions = existingCategories.Count == 0 
                ? SuggestNewCategories(text, maxSuggestions) 
                : new List<string>();

            // Làm sạch lại lần cuối
            metadata.Title = CleanTitle(metadata.Title ?? string.Empty);
            metadata.Author = CleanPersonName(metadata.Author ?? string.Empty);
            metadata.Publisher = CleanPublisher(metadata.Publisher);

            return new PdfScanResult
            {
                ExtractedText = text,
                SuggestedExistingCategories = existingCategories,
                SuggestedNewCategories = newCategorySuggestions,
                Title = metadata.Title ?? string.Empty,
                Author = metadata.Author ?? string.Empty,
                Publisher = metadata.Publisher,
                PublicationYear = metadata.PublicationYear,
                UsedOcr = true
            };
        }

        /// <summary>
        /// Extract tiêu đề từ OCR text với nhiều phương pháp cải thiện
        /// </summary>
        private string ExtractTitleFromOcrText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Lấy 1000 ký tự đầu (thường tiêu đề ở đầu)
            var firstPart = text.Length > 1000 ? text.Substring(0, 1000) : text;
            
            var lines = firstPart.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Take(50)
                .ToList();

            // Loại bỏ các từ khóa không mong muốn (mở rộng danh sách)
            var excludeKeywords = new[]
            {
                "PUBLISHER", "publisher", "calibre", "CALIBRE", "ebook", "EBOOK",
                "copyright", "bản quyền", "mục lục", "table of contents",
                "www.", ".com", "sachvui", "watermark", "pdf", "scanner",
                "biểu ghi biên mục", "trước xuất bản", "general sci", "general sciences",
                "library", "cataloging", "thư viện", "khth", "tp.hcm", "hcm",
                "text ©", "illustrations ©", "bản tiếng việt", "tiếng việt",
                "michael cox", "michael tickner", "nhà xuất bản trẻ"
            };

            // 1. Tìm dòng có độ dài hợp lý và không chứa từ khóa loại trừ
            // Ưu tiên các dòng có chữ cái Việt Nam và độ dài hợp lý
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.Length >= 10 && trimmed.Length <= 150)
                {
                    var upper = trimmed.ToUpper();
                    var lower = trimmed.ToLower();
                    
                    // Kiểm tra xem có chứa từ khóa loại trừ không
                    var containsExclude = excludeKeywords.Any(k => 
                        upper.Contains(k.ToUpper()) || 
                        lower.Contains(k.ToLower()) ||
                        trimmed.Contains(k, StringComparison.OrdinalIgnoreCase));
                    
                    if (!containsExclude)
                    {
                        // Kiểm tra xem có phải là tiêu đề không (có chữ cái và không chỉ là số)
                        if (trimmed.Any(char.IsLetter))
                        {
                            // Loại bỏ các ký tự đặc biệt ở đầu và cuối
                            trimmed = System.Text.RegularExpressions.Regex.Replace(trimmed, @"^[^\wÀ-ỹ]+|[^\wÀ-ỹ]+$", "");
                            if (trimmed.Length >= 5)
                            {
                                return trimmed;
                            }
                        }
                    }
                }
            }

            // 2. Fallback: tìm dòng đầu tiên hợp lý (không chứa từ khóa loại trừ)
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.Length >= 5 && trimmed.Length <= 200 && trimmed.Any(char.IsLetter))
                {
                    var upper = trimmed.ToUpper();
                    var lower = trimmed.ToLower();
                    
                    var containsExclude = excludeKeywords.Any(k => 
                        upper.Contains(k.ToUpper()) || 
                        lower.Contains(k.ToLower()) ||
                        trimmed.Contains(k, StringComparison.OrdinalIgnoreCase));
                    
                    if (!containsExclude)
                    {
                        // Loại bỏ các ký tự đặc biệt
                        trimmed = System.Text.RegularExpressions.Regex.Replace(trimmed, @"^[^\wÀ-ỹ]+|[^\wÀ-ỹ]+$", "");
                        if (trimmed.Length >= 5)
                        {
                            return trimmed;
                        }
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Extract tác giả từ OCR text với nhiều phương pháp cải thiện
        /// </summary>
        private string ExtractAuthorFromOcrText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Lấy 2000 ký tự đầu
            var firstPart = text.Length > 2000 ? text.Substring(0, 2000) : text;

            // 1. Tìm pattern "Tác giả:", "Author:", "By:", v.v.
            var patterns = new[]
            {
                @"(?im)(?:tác\s+giả|author|by|writer|nhà\s+văn|biên\s+soạn)\s*[:\-]+\s*(.+?)(?:\n|$)",
                @"(?im)^\s*(.+?)\s*(?:tác\s+giả|author|by|writer)",
                @"(?im)(?:^|\n)\s*([A-Z][a-z]+(?:\s+[A-Z][a-z]+)+)\s*(?:tác\s+giả|author|by)"
            };

            foreach (var pattern in patterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(firstPart, pattern);
                if (match.Success && match.Groups.Count > 1)
                {
                    var author = match.Groups[match.Groups.Count - 1].Value.Trim();
                    if (!string.IsNullOrWhiteSpace(author) && author.Length >= 3 && author.Length <= 100)
                    {
                        // Loại bỏ các từ không phải tên tác giả
                        if (!author.ToUpper().Contains("PUBLISHER") && 
                            !author.ToUpper().Contains("CALIBRE") &&
                            !author.ToUpper().Contains("EBOOK"))
                        {
                            return CleanPersonName(author);
                        }
                    }
                }
            }

            // 2. Tìm dòng có format tên người (chữ cái đầu viết hoa, không quá dài)
            var lines = firstPart.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Take(30)
                .ToList();

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                // Tên tác giả thường có 2-4 từ, mỗi từ bắt đầu bằng chữ hoa
                if (trimmed.Length >= 5 && trimmed.Length <= 80)
                {
                    var words = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length >= 2 && words.Length <= 5)
                    {
                        // Kiểm tra xem có phải tên người không (các từ bắt đầu bằng chữ hoa)
                        var allStartWithUpper = words.All(w => w.Length > 0 && char.IsUpper(w[0]));
                        if (allStartWithUpper && !trimmed.ToUpper().Contains("PUBLISHER"))
                        {
                            return CleanPersonName(trimmed);
                        }
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Extract nhà xuất bản từ OCR text với nhiều phương pháp cải thiện
        /// </summary>
        private string? ExtractPublisherFromOcrText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Lấy 2000 ký tự đầu
            var firstPart = text.Length > 2000 ? text.Substring(0, 2000) : text;

            // Loại bỏ các từ không phải NXB (mở rộng danh sách)
            var excludeKeywords = new[] 
            { 
                "calibre", "CALIBRE", "ebook", "EBOOK", "PUBLISHER", "publisher",
                "general sciences", "library", "thư viện", "khth", "tp.hcm",
                "cataloging", "biểu ghi", "michael cox", "michael tickner"
            };

            // 1. Tìm pattern "Nhà xuất bản:", "NXB:", "Publisher:", v.v.
            var patterns = new[]
            {
                @"(?im)(?:nhà\s+xuất\s+bản|nxb|publisher|publishing\s+house)\s*[:\-]+\s*(.+?)(?:\n|$)",
                @"(?im)^\s*(.+?)\s*(?:nhà\s+xuất\s+bản|nxb|publisher)"
            };

            foreach (var pattern in patterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(firstPart, pattern);
                if (match.Success && match.Groups.Count > 1)
                {
                    var publisher = match.Groups[match.Groups.Count - 1].Value.Trim();
                    if (!string.IsNullOrWhiteSpace(publisher) && publisher.Length >= 3 && publisher.Length <= 150)
                    {
                        var upper = publisher.ToUpper();
                        if (!excludeKeywords.Any(k => upper.Contains(k)))
                        {
                            return CleanPublisher(publisher);
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Quét PDF và đề xuất thể loại cùng với metadata (kết hợp cả hai phương pháp)
        /// Tự động chọn phương pháp: text extraction nếu PDF searchable, OCR nếu không
        /// </summary>
        public async Task<PdfScanResult> ScanPdfAndExtractAllAsync(Stream pdfStream, int maxSuggestions = 5)
        {
            string text;
            bool usedOcr = false;

            try
            {
                // Reset stream để kiểm tra (nếu có thể)
                if (pdfStream.CanSeek)
                {
                    pdfStream.Position = 0;
                }
                
                // Thử extract text trực tiếp trước (phương pháp cũ - nhanh hơn)
                bool isSearchable = IsPdfSearchable(pdfStream);
                
                if (isSearchable)
                {
                    // PDF có searchable text - dùng phương pháp cũ
                    if (pdfStream.CanSeek)
                    {
                        pdfStream.Position = 0;
                    }
                    text = await ExtractTextFromPdfAsync(pdfStream);
                }
                else
                {
                    // PDF không có searchable text - dùng OCR
                    if (pdfStream.CanSeek)
                    {
                        pdfStream.Position = 0;
                    }
                    text = await ExtractTextWithOcrAsync(pdfStream);
                    usedOcr = true;
                }
            }
            catch (Exception ex)
            {
                // Nếu phương pháp cũ lỗi, thử OCR
                try
                {
                    if (pdfStream.CanSeek)
                    {
                        pdfStream.Position = 0;
                    }
                    text = await ExtractTextWithOcrAsync(pdfStream);
                    usedOcr = true;
                }
                catch (Exception ocrEx)
                {
                    throw new Exception(
                        $"Không thể đọc PDF bằng cả hai phương pháp. / Unable to read PDF with both methods.\n" +
                        $"Text extraction error: {ex.Message}\n" +
                        $"OCR error: {ocrEx.Message}", 
                        ex);
                }
            }
            
            // Reset lại để extract metadata (nếu có thể)
            if (pdfStream.CanSeek)
            {
                pdfStream.Position = 0;
            }
            var metadata = ExtractMetadata(pdfStream, text);
            
            var existingCategories = await SuggestCategoriesAsync(text, maxSuggestions);
            
            // Nếu không tìm thấy thể loại hiện có, đề xuất thể loại mới
            var newCategorySuggestions = existingCategories.Count == 0 
                ? SuggestNewCategories(text, maxSuggestions) 
                : new List<string>();

            // Extract tác giả từ text nếu chưa có
            if (string.IsNullOrWhiteSpace(metadata.Author))
            {
                metadata.Author = ExtractAuthorFromText(text);
            }

            // Làm sạch tiêu đề lần cuối (tránh watermark lặp lại)
            var cleanTitle = CleanTitle(metadata.Title);

            return new PdfScanResult
            {
                ExtractedText = text.Length > 0 ? text.Substring(0, Math.Min(500, text.Length)) : string.Empty, // Lấy 500 ký tự đầu để preview
                SuggestedExistingCategories = existingCategories,
                SuggestedNewCategories = newCategorySuggestions,
                Title = cleanTitle,
                Author = metadata.Author,
                Publisher = metadata.Publisher,
                PublicationYear = metadata.PublicationYear,
                UsedOcr = usedOcr // Thêm flag để biết đã dùng OCR hay chưa
            };
        }

        // ====== Helpers làm sạch metadata ======
        private static readonly string[] NoiseTokens =
        {
            "www.sachvui.com", "sachvui.com", "sachvui", "a-pdf watermark",
            "microsoft word", "pdf watermark", "demo version", "scanned by",
            "untitled", "document", "powerpoint", "adobe pdf library",
            "ebook.edu.vn", "tailieu.vn", "thuvien ebook", "thuvienso", "hoclieu",
            "www.", ".com", ".net", ".org"
        };

        private string CleanTitle(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            var title = raw.Trim();
            var lower = title.ToLower();

            // Nếu chứa watermark / site name thì bỏ
            if (NoiseTokens.Any(t => lower.Contains(t)))
            {
                return string.Empty;
            }

            // Giới hạn độ dài để tránh title quá dài và chứa nhiều rác
            if (title.Length > 200)
            {
                title = title.Substring(0, 197) + "...";
            }

            return title;
        }

        private string CleanPersonName(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            var name = raw.Trim();
            var lower = name.ToLower();

            if (NoiseTokens.Any(t => lower.Contains(t)))
                return string.Empty;

            if (name.Length > 120)
                name = name.Substring(0, 117) + "...";

            return name;
        }

        private string? CleanPublisher(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var publisher = raw.Trim();
            var lower = publisher.ToLower();

            if (NoiseTokens.Any(t => lower.Contains(t)))
                return null;

            if (publisher.Length > 150)
                publisher = publisher.Substring(0, 147) + "...";

            return publisher;
        }

        private bool IsMostlyUpper(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            var letters = input.Where(char.IsLetter).ToArray();
            if (letters.Length == 0) return false;
            int upper = letters.Count(char.IsUpper);
            double ratio = (double)upper / letters.Length;
            return ratio >= 0.6;
        }

        /// <summary>
        /// Quét PDF và đề xuất thể loại (kết hợp cả hai phương pháp) - Giữ lại để tương thích
        /// </summary>
        public async Task<CategorySuggestionResult> ScanPdfAndSuggestCategoriesAsync(Stream pdfStream, int maxSuggestions = 5)
        {
            var result = await ScanPdfAndExtractAllAsync(pdfStream, maxSuggestions);
            return new CategorySuggestionResult
            {
                ExtractedText = result.ExtractedText,
                SuggestedExistingCategories = result.SuggestedExistingCategories,
                SuggestedNewCategories = result.SuggestedNewCategories
            };
        }
    }

    public class BookMetadata
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
    }

    public class CategorySuggestionResult
    {
        public string ExtractedText { get; set; } = string.Empty;
        public List<string> SuggestedExistingCategories { get; set; } = new();
        public List<string> SuggestedNewCategories { get; set; } = new();
    }

    public class PdfScanResult : CategorySuggestionResult
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public bool UsedOcr { get; set; } = false; // Flag để biết đã dùng OCR hay không
    }
}

