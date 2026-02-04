# Tính Năng Phân Tích Vân Tay

## Tổng Quan

Tính năng cho phép người dùng upload ảnh vân tay (1-10 ngón) và nhận được:
- Phân tích loại vân tay (Loop, Whorl, Arch, Composite)
- Đánh giá chất lượng ảnh
- Đề xuất nghề nghiệp phù hợp dựa trên đặc điểm vân tay

## Cách Sử Dụng

### 1. Upload Ảnh Vân Tay

1. Truy cập trang `/Fingerprint`
2. Click "Chọn File" hoặc kéo thả ảnh vào vùng upload
3. Chọn ngón tay tương ứng cho mỗi ảnh từ dropdown
4. Click "Upload và Phân Tích"

### 2. Xem Kết Quả

- Hệ thống tự động phân tích sau khi upload
- Xem lịch sử phân tích ở phía dưới
- Click vào từng submission để xem chi tiết

### 3. Yêu Cầu Ảnh

- **Định dạng**: JPG, JPEG, PNG
- **Kích thước**: Tối đa 5MB/ảnh
- **Số lượng**: 1-10 ảnh
- **Chất lượng**: Ảnh rõ nét, đủ sáng

## Cải Tiến So Với Phiên Bản Cũ

### Trước:
- ❌ Bắt buộc upload theo thứ tự cố định
- ❌ Không biết ảnh nào là ngón nào
- ❌ Khó sử dụng nếu chỉ muốn upload vài ngón

### Sau:
- ✅ Tự do chọn ngón tay cho mỗi ảnh
- ✅ Dropdown rõ ràng với nhóm "Tay trái" và "Tay phải"
- ✅ Linh hoạt: upload 1, 2, 5, hoặc 10 ngón tùy ý
- ✅ Validation: không cho phép trùng ngón tay
- ✅ UI/UX được cải thiện đáng kể

## Kiến Trúc

```
┌─────────────────┐
│   Frontend      │
│  (fingerprint.js)│
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  Controller     │
│ (Fingerprint    │
│  Controller.cs) │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│   Service       │
│ (Fingerprint    │
│  Service.cs)    │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│   Database      │
│ - Submissions   │
│ - Images        │
└─────────────────┘
```

## Files Đã Thay Đổi

### Backend
- ✅ `FinAI.ViewModels/FingerprintViewModel.cs` - Thêm ViewModel mới
- ✅ `FinAI.Services/IFingerprintService.cs` - Interface mới
- ✅ `FinAI.Services/FingerprintService.cs` - Service implementation
- ✅ `FinAI.WebPortal/Controllers/FingerprintController.cs` - Cập nhật logic
- ✅ `FinAI.WebPortal/Program.cs` - Đăng ký service

### Frontend
- ✅ `wwwroot/js/fingerprint.js` - Logic chọn ngón tay
- ✅ `wwwroot/css/fingerprint.css` - Style cho dropdown

### Documentation
- ✅ `FINGERPRINT_ANALYSIS_GUIDE.md` - Hướng dẫn chi tiết
- ✅ `FINGERPRINT_FEATURE_README.md` - Tổng quan tính năng

## API Endpoints

### POST /Fingerprint/UploadFingerprints
Upload ảnh vân tay với thông tin ngón tay

**Request:**
```
Content-Type: multipart/form-data

files: [File, File, ...]
fingerCodes: [string, string, ...]
submissionType: string (default: "manual")
```

**Response:**
```json
{
  "message": "Upload thành công!",
  "submissionId": "guid",
  "status": "processing"
}
```

### POST /Fingerprint/AnalyzeFingerprints
Phân tích vân tay đã upload

**Request:**
```
?submissionId={guid}
```

**Response:**
```json
{
  "message": "Phân tích hoàn tất!",
  "submissionId": "guid",
  "status": "completed"
}
```

### GET /Fingerprint/GetSubmissions
Lấy danh sách submissions của user

**Response:**
```json
[
  {
    "submissionId": "guid",
    "userId": "guid",
    "status": "completed",
    "submissionType": "manual",
    "createdAt": "2026-02-04T10:00:00",
    "images": [...]
  }
]
```

### GET /Fingerprint/GetSubmissionDetail
Lấy chi tiết một submission

**Request:**
```
?submissionId={guid}
```

**Response:**
```json
{
  "submissionId": "guid",
  "status": "completed",
  "createdAt": "2026-02-04T10:00:00",
  "images": [
    {
      "imageId": "guid",
      "fingerCode": "thumb_left",
      "imageUrl": "/uploads/...",
      "patternType": "Loop",
      "confidenceScore": 0.92,
      "qualityScore": 85
    }
  ],
  "reports": [...]
}
```

## Finger Codes

| Code | Tên Tiếng Việt | English |
|------|----------------|---------|
| `thumb_left` | Ngón cái trái | Left Thumb |
| `index_left` | Ngón trỏ trái | Left Index |
| `middle_left` | Ngón giữa trái | Left Middle |
| `ring_left` | Ngón áp út trái | Left Ring |
| `pinky_left` | Ngón út trái | Left Pinky |
| `thumb_right` | Ngón cái phải | Right Thumb |
| `index_right` | Ngón trỏ phải | Right Index |
| `middle_right` | Ngón giữa phải | Right Middle |
| `ring_right` | Ngón áp út phải | Right Ring |
| `pinky_right` | Ngón út phải | Right Pinky |

## Pattern Types

| Type | Mô Tả | Tỷ Lệ |
|------|-------|-------|
| Loop | Vân hình vòng | ~60-70% |
| Whorl | Vân hình xoáy | ~25-35% |
| Arch | Vân hình vòm | ~5% |
| Composite | Vân hỗn hợp | Hiếm |

## TODO - Tích Hợp AI

Hiện tại hệ thống sử dụng **mock data** cho phân tích. Để tích hợp AI thực tế:

1. **Chọn AI Platform:**
   - Azure Custom Vision (Recommended)
   - TensorFlow + Python API
   - ML.NET

2. **Train Model:**
   - Thu thập dataset vân tay có label
   - Train model phân loại 4 pattern types
   - Đánh giá accuracy, precision, recall

3. **Implement:**
   - Cập nhật `FingerprintService.DetectPatternTypeAsync()`
   - Cập nhật `FingerprintService.ValidateImageQualityAsync()`
   - Test thoroughly

4. **Deploy:**
   - Setup AI service endpoint
   - Configure credentials
   - Monitor performance

Xem chi tiết trong `FINGERPRINT_ANALYSIS_GUIDE.md`

## Testing

```bash
# Build project
cd FinAI/src/FinAI.WebPortal
dotnet build

# Run
dotnet run

# Access
http://localhost:5000/Fingerprint
```

## Support

Nếu có vấn đề:
1. Check console logs
2. Check browser DevTools
3. Verify database connection
4. Check file permissions for uploads folder

## License

Internal use only - FinAI Project
