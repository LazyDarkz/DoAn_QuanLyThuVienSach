# Hướng dẫn tích hợp AI để cải thiện OCR

## Tổng quan

Dự án đã được tích hợp sẵn `AiEnhancementService` để hỗ trợ cải thiện OCR và extraction metadata bằng các AI API:
- **OpenAI GPT** - Làm sạch text và extract metadata
- **Google Cloud Vision API** - OCR chất lượng cao
- **Azure Computer Vision** - OCR với hỗ trợ tiếng Việt tốt
- **Google GenAI (Gemini)** - Extract metadata với retry logic

## Cấu hình

### 1. OpenAI GPT (Khuyến nghị cho extract metadata)

1. Đăng ký tài khoản tại: https://platform.openai.com/
2. Tạo API Key
3. Thêm vào `appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-api-key-here",
    "Enabled": true
  }
}
```

**Chi phí:** ~$0.002 per 1K tokens (rất rẻ cho việc extract metadata)

### 2. Google Cloud Vision API (Khuyến nghị cho OCR chất lượng cao)

1. Tạo project trên Google Cloud Console
2. Bật Cloud Vision API
3. Tạo API Key
4. Thêm vào `appsettings.json`:

```json
{
  "GoogleCloudVision": {
    "ApiKey": "your-api-key-here",
    "Enabled": true
  }
}
```

**Chi phí:** $1.50 per 1,000 images (miễn phí 1,000 images/tháng đầu tiên)

### 3. Azure Computer Vision (Tốt cho tiếng Việt)

1. Tạo Azure account
2. Tạo Computer Vision resource
3. Lấy Endpoint và API Key
4. Thêm vào `appsettings.json`:

```json
{
  "AzureVision": {
    "Endpoint": "https://your-region.api.cognitive.microsoft.com",
    "ApiKey": "your-api-key-here",
    "Enabled": true
  }
}
```

**Chi phí:** $1 per 1,000 transactions (miễn phí 5,000 transactions/tháng đầu tiên)

## Cách hoạt động

### Khi có AI Service:

1. **OCR với Tesseract** (như hiện tại)
2. **AI Enhancement** (nếu có API keys):
   - Làm sạch text OCR bằng GPT
   - Extract metadata chính xác hơn bằng GPT
   - Hoặc dùng Google Vision/Azure Vision để OCR lại với chất lượng cao hơn

### Khi không có AI Service:

- Hoạt động như bình thường với Tesseract OCR
- Không có lỗi, chỉ không có tính năng AI enhancement

## Ưu điểm của từng API

### OpenAI GPT:
- ✅ Extract metadata rất chính xác
- ✅ Hiểu ngữ cảnh và loại bỏ noise tốt
- ✅ Hỗ trợ tiếng Việt tốt
- ❌ Cần text đã OCR sẵn (không OCR trực tiếp)

### Google Cloud Vision:
- ✅ OCR chất lượng rất cao
- ✅ Hỗ trợ nhiều ngôn ngữ
- ✅ Miễn phí 1,000 images/tháng
- ❌ Cần upload ảnh lên Google Cloud

### Azure Computer Vision:
- ✅ OCR tốt cho tiếng Việt
- ✅ Hỗ trợ Read API (tốt cho document)
- ✅ Miễn phí 5,000 transactions/tháng
- ❌ Cần Azure account

## Khuyến nghị

**Cho dự án này:**
1. **OpenAI GPT** - Để extract metadata chính xác (rẻ và hiệu quả)
2. **Tesseract** - Giữ làm OCR chính (miễn phí, đã tích hợp sẵn)
3. **Google Vision/Azure** - Chỉ dùng khi cần OCR chất lượng cực cao

## Lưu ý bảo mật

- **KHÔNG** commit API keys vào Git
- Thêm `appsettings.json` vào `.gitignore` nếu chưa có
- Dùng User Secrets cho development:
  ```bash
  dotnet user-secrets set "OpenAI:ApiKey" "your-key"
  ```

## Testing

Sau khi cấu hình API keys, test bằng cách:
1. Upload một PDF scanned
2. Chọn "Quét bằng OCR"
3. Kiểm tra console log để xem AI có được gọi không
4. So sánh kết quả với và không có AI

