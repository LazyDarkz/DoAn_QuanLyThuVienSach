using System.Text;
using System.Text.Json;
using System.Net.Http;

namespace DoAn_QuanLyThuVienSach.Services
{
    /// <summary>
    /// Service để tích hợp AI API nhằm cải thiện OCR và extraction metadata
    /// Hỗ trợ: OpenAI GPT, Google Cloud Vision, Azure Computer Vision
    /// </summary>
    public class AiEnhancementService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public AiEnhancementService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Sử dụng OpenAI GPT để làm sạch và extract metadata từ OCR text
        /// </summary>
        public async Task<EnhancedMetadata?> EnhanceWithOpenAiAsync(string ocrText)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return null; // Không có API key, bỏ qua
            }

            try
            {
                var prompt = $@"Từ đoạn text OCR sau đây, hãy extract và trả về JSON với format:
{{
    ""title"": ""tiêu đề sách"",
    ""author"": ""tên tác giả"",
    ""publisher"": ""nhà xuất bản"",
    ""publicationYear"": năm xuất bản (số),
    ""description"": ""mô tả ngắn gọn (100-200 từ)""
}}

Loại bỏ các từ như: PUBLISHER, calibre, CALIBRE, ebook, watermark, copyright, biểu ghi biên mục.

Text OCR:
{ocrText.Substring(0, Math.Min(2000, ocrText.Length))}";

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "Bạn là chuyên gia extract metadata từ sách. Trả về JSON hợp lệ." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.3,
                    max_tokens = 500
                };

                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<OpenAiResponse>(jsonResponse);
                    
                    if (result?.Choices != null && result.Choices.Length > 0)
                    {
                        var content = result.Choices[0].Message.Content;
                        // Parse JSON từ response
                        var metadata = JsonSerializer.Deserialize<EnhancedMetadata>(content);
                        return metadata;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OpenAI API Error: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Sử dụng Google Cloud Vision API để cải thiện OCR
        /// </summary>
        public async Task<string?> EnhanceOcrWithGoogleVisionAsync(byte[] imageBytes)
        {
            var apiKey = _configuration["GoogleCloudVision:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return null;
            }

            try
            {
                var base64Image = Convert.ToBase64String(imageBytes);
                var requestBody = new
                {
                    requests = new[]
                    {
                        new
                        {
                            image = new { content = base64Image },
                            features = new[]
                            {
                                new { type = "TEXT_DETECTION", maxResults = 1 },
                                new { type = "DOCUMENT_TEXT_DETECTION", maxResults = 1 }
                            },
                            imageContext = new
                            {
                                languageHints = new[] { "vi", "en" }
                            }
                        }
                    }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, 
                    $"https://vision.googleapis.com/v1/images:annotate?key={apiKey}");
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<GoogleVisionResponse>(jsonResponse);
                    
                    if (result?.Responses != null && result.Responses.Length > 0)
                    {
                        // Ưu tiên DOCUMENT_TEXT_DETECTION nếu có
                        var fullTextAnnotation = result.Responses[0].FullTextAnnotation;
                        if (fullTextAnnotation != null && !string.IsNullOrWhiteSpace(fullTextAnnotation.Text))
                        {
                            return fullTextAnnotation.Text;
                        }
                        
                        // Fallback: TEXT_DETECTION
                        var textAnnotations = result.Responses[0].TextAnnotations;
                        if (textAnnotations != null && textAnnotations.Length > 0)
                        {
                            return textAnnotations[0].Description;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Google Vision API Error: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Sử dụng Azure Computer Vision để cải thiện OCR
        /// </summary>
        public async Task<string?> EnhanceOcrWithAzureVisionAsync(byte[] imageBytes)
        {
            var endpoint = _configuration["AzureVision:Endpoint"];
            var apiKey = _configuration["AzureVision:ApiKey"];
            
            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(apiKey))
            {
                return null;
            }

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, 
                    $"{endpoint}/vision/v3.2/read/analyze?language=vi");
                request.Headers.Add("Ocp-Apim-Subscription-Key", apiKey);
                request.Content = new ByteArrayContent(imageBytes);
                request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    // Azure trả về operation location, cần poll để lấy kết quả
                    var operationLocation = response.Headers.GetValues("Operation-Location").FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(operationLocation))
                    {
                        // Poll để lấy kết quả (simplified - trong thực tế cần retry logic)
                        await Task.Delay(2000);
                        var resultRequest = new HttpRequestMessage(HttpMethod.Get, operationLocation);
                        resultRequest.Headers.Add("Ocp-Apim-Subscription-Key", apiKey);
                        
                        var resultResponse = await _httpClient.SendAsync(resultRequest);
                        if (resultResponse.IsSuccessStatusCode)
                        {
                            var jsonResponse = await resultResponse.Content.ReadAsStringAsync();
                            var result = JsonSerializer.Deserialize<AzureVisionResponse>(jsonResponse);
                            
                            if (result?.AnalyzeResult?.ReadResults != null)
                            {
                                var textBuilder = new StringBuilder();
                                foreach (var page in result.AnalyzeResult.ReadResults)
                                {
                                    if (page.Lines != null)
                                    {
                                        foreach (var line in page.Lines)
                                        {
                                            textBuilder.AppendLine(line.Text);
                                        }
                                    }
                                }
                                return textBuilder.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Azure Vision API Error: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Sử dụng Google GenAI (Gemini) để extract metadata từ OCR text
        /// </summary>
        public async Task<EnhancedMetadata?> EnhanceWithGoogleGenAiAsync(string ocrText)
        {
            var apiKey = _configuration["GoogleGenAI:ApiKey"];
            var enabled = _configuration.GetValue<bool>("GoogleGenAI:Enabled", false);
            
            if (!enabled || string.IsNullOrWhiteSpace(apiKey))
            {
                System.Diagnostics.Debug.WriteLine("Google GenAI không được kích hoạt hoặc không có API key");
                return null;
            }

            try
            {
                // Số lần thử lại tối đa
                const int maxRetries = 3;
                int retryCount = 0;
                bool success = false;
                EnhancedMetadata? result = null;
                
                while (!success && retryCount < maxRetries)
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine($"Đang thử gọi Google GenAI API (lần {retryCount + 1})...");
                        
                        var prompt = $@"Từ đoạn text OCR sau đây, hãy extract và trả về JSON với format:
{{
    ""title"": ""tiêu đề sách"",
    ""author"": ""tên tác giả"",
    ""publisher"": ""nhà xuất bản"",
    ""publicationYear"": năm xuất bản (số),
    ""description"": ""mô tả ngắn gọn (100-200 từ)""
}}

Loại bỏ các từ như: PUBLISHER, calibre, CALIBRE, ebook, watermark, copyright, biểu ghi biên mục.

Text OCR:
{ocrText.Substring(0, Math.Min(2000, ocrText.Length))}";

                        // Sử dụng HttpClient trực tiếp
                        var requestBody = new
                        {
                            contents = new[]
                            {
                                new
                                {
                                    parts = new[]
                                    {
                                        new { text = prompt }
                                    }
                                }
                            }
                        };

                        var json = JsonSerializer.Serialize(requestBody);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        
                        var response = await _httpClient.PostAsync(
                            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
                            content
                        );
                        
                        var responseContent = await response.Content.ReadAsStringAsync();
                        
                        if (response.IsSuccessStatusCode)
                        {
                            var apiResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                            
                            if (apiResponse.TryGetProperty("candidates", out var candidates) && 
                                candidates.GetArrayLength() > 0)
                            {
                                var candidate = candidates[0];
                                if (candidate.TryGetProperty("content", out var contentElement) &&
                                    contentElement.TryGetProperty("parts", out var parts) &&
                                    parts.GetArrayLength() > 0)
                                {
                                    var text = parts[0].GetProperty("text").GetString();
                                    
                                    // Parse JSON từ response
                                    result = JsonSerializer.Deserialize<EnhancedMetadata>(text);
                                    if (result != null)
                                    {
                                        success = true;
                                        System.Diagnostics.Debug.WriteLine("Google GenAI thành công!");
                                    }
                                }
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi HTTP {response.StatusCode}: {responseContent}");
                            retryCount++;
                            await Task.Delay(1000 * retryCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        retryCount++;
                        System.Diagnostics.Debug.WriteLine($"Lỗi Google GenAI lần {retryCount}: {ex.Message}");
                        if (retryCount >= maxRetries)
                        {
                            throw;
                        }
                        await Task.Delay(1000 * retryCount);
                    }
                }
                
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Google GenAI API Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Làm sạch và chuẩn hóa text từ OCR bằng AI
        /// </summary>
        public async Task<string> CleanOcrTextWithAiAsync(string rawOcrText)
        {
            // Nếu có OpenAI, dùng để làm sạch text
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (!string.IsNullOrWhiteSpace(apiKey) && rawOcrText.Length > 100)
            {
                try
                {
                    var prompt = $@"Làm sạch và chuẩn hóa đoạn text OCR sau đây. 
Loại bỏ các lỗi OCR phổ biến, sửa lỗi chính tả, và format lại cho dễ đọc.
Giữ nguyên nội dung chính, chỉ sửa lỗi và format.

Text OCR:
{rawOcrText.Substring(0, Math.Min(3000, rawOcrText.Length))}";

                    var requestBody = new
                    {
                        model = "gpt-3.5-turbo",
                        messages = new[]
                        {
                            new { role = "user", content = prompt }
                        },
                        temperature = 0.2,
                        max_tokens = 2000
                    };

                    var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
                    request.Headers.Add("Authorization", $"Bearer {apiKey}");
                    request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OpenAiResponse>(jsonResponse);
                        
                        if (result?.Choices != null && result.Choices.Length > 0)
                        {
                            return result.Choices[0].Message.Content;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"AI Clean Text Error: {ex.Message}");
                }
            }

            // Fallback: return original text
            return rawOcrText;
        }
    }

    // DTOs cho API responses
    public class EnhancedMetadata
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? Description { get; set; }
    }

    public class OpenAiResponse
    {
        public OpenAiChoice[]? Choices { get; set; }
    }

    public class OpenAiChoice
    {
        public OpenAiMessage? Message { get; set; }
    }

    public class OpenAiMessage
    {
        public string? Content { get; set; }
    }

    public class GoogleVisionResponse
    {
        public GoogleVisionAnnotateResponse[]? Responses { get; set; }
    }

    public class GoogleVisionAnnotateResponse
    {
        public GoogleVisionTextAnnotation? FullTextAnnotation { get; set; }
        public GoogleVisionTextAnnotation[]? TextAnnotations { get; set; }
    }

    public class GoogleVisionTextAnnotation
    {
        public string? Description { get; set; }
        public string? Text { get; set; }
    }

    public class AzureVisionResponse
    {
        public AzureVisionAnalyzeResult? AnalyzeResult { get; set; }
    }

    public class AzureVisionAnalyzeResult
    {
        public AzureVisionReadResult[]? ReadResults { get; set; }
    }

    public class AzureVisionReadResult
    {
        public AzureVisionLine[]? Lines { get; set; }
    }

    public class AzureVisionLine
    {
        public string? Text { get; set; }
    }
}

