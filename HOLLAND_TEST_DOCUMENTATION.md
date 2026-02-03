# Tài liệu: Bài Test Holland (RIASEC) - Cách tính điểm

## 📋 Tổng quan

Bài test Holland (còn gọi là RIASEC) là một công cụ đánh giá tính cách nghề nghiệp được phát triển bởi nhà tâm lý học John L. Holland. Test này giúp xác định sở thích và xu hướng nghề nghiệp của một người dựa trên 6 loại tính cách.

## 🎯 6 Loại Tính Cách RIASEC

### 1. **R - Realistic (Thực tế)**
- **Đặc điểm**: Thích làm việc với tay, máy móc, công cụ
- **Môi trường**: Ngoài trời, kỹ thuật, thực hành
- **Nghề nghiệp**: Kỹ sư cơ khí, Thợ điện, Kiến trúc sư xây dựng, Phi công

### 2. **I - Investigative (Nghiên cứu)**
- **Đặc điểm**: Thích tư duy, phân tích, giải quyết vấn đề
- **Môi trường**: Nghiên cứu, khoa học, học thuật
- **Nghề nghiệp**: Nhà khoa học, Bác sĩ, Dược sĩ, Kỹ sư phần mềm

### 3. **A - Artistic (Nghệ thuật)**
- **Đặc điểm**: Sáng tạo, thích thể hiện bản thân qua nghệ thuật
- **Môi trường**: Tự do, sáng tạo, nghệ thuật
- **Nghề nghiệp**: Họa sĩ, Nhạc sĩ, Nhà thiết kế, Nhà văn

### 4. **S - Social (Xã hội)**
- **Đặc điểm**: Thích giúp đỡ, dạy dạy, chăm sóc người khác
- **Môi trường**: Hợp tác, giao tiếp, hỗ trợ
- **Nghề nghiệp**: Giáo viên, Tư vấn viên, Y tá, Nhà tâm lý học

### 5. **E - Enterprising (Doanh nghiệp)**
- **Đặc điểm**: Thích lãnh đạo, thuyết phục, bán hàng
- **Môi trường**: Cạnh tranh, kinh doanh, quản lý
- **Nghề nghiệp**: Doanh nhân, Nhà quản lý, Luật sư, Giám đốc marketing

### 6. **C - Conventional (Truyền thống)**
- **Đặc điểm**: Thích tổ chức, sắp xếp, làm việc với dữ liệu
- **Môi trường**: Có cấu trúc, quy tắc rõ ràng
- **Nghề nghiệp**: Kế toán, Thư ký, Nhân viên ngân hàng, Quản trị viên

---

## 🔢 Cách Tính Điểm

### Bước 1: Thu thập câu trả lời
Mỗi câu hỏi trong bài test Holland có **5 đáp án** theo thang Likert:

| Đáp án | Mức độ | Điểm (PointValue) |
|--------|--------|-------------------|
| 1 | Hoàn toàn không đồng ý | 1 điểm |
| 2 | Không đồng ý | 2 điểm |
| 3 | Trung lập | 3 điểm |
| 4 | Đồng ý | 4 điểm |
| 5 | Hoàn toàn đồng ý | 5 điểm |

**Ví dụ câu hỏi:**
```
Câu 1: "Tôi thích làm việc với máy móc và công cụ"
ScoreDimension: R (Realistic)

Đáp án:
○ 1 - Hoàn toàn không đồng ý (1 điểm)
○ 2 - Không đồng ý (2 điểm)
○ 3 - Trung lập (3 điểm)
○ 4 - Đồng ý (4 điểm)
● 5 - Hoàn toàn đồng ý (5 điểm) ← Người dùng chọn

→ Chiều R nhận được 5 điểm
```

- Mỗi câu hỏi thuộc về 1 trong 6 chiều RIASEC (được lưu trong `ScoreDimension`)
- Người dùng chọn mức độ từ 1-5
- Điểm được cộng vào chiều tương ứng

### Bước 2: Tính tổng điểm cho mỗi chiều

**Giả sử bài test có 60 câu hỏi (mỗi chiều 10 câu):**

```csharp
// Ví dụ: Người dùng trả lời 10 câu thuộc chiều R (Realistic)
Câu 1 (R): Chọn 5 điểm
Câu 2 (R): Chọn 4 điểm
Câu 3 (R): Chọn 5 điểm
Câu 4 (R): Chọn 3 điểm
Câu 5 (R): Chọn 5 điểm
Câu 6 (R): Chọn 4 điểm
Câu 7 (R): Chọn 5 điểm
Câu 8 (R): Chọn 4 điểm
Câu 9 (R): Chọn 5 điểm
Câu 10 (R): Chọn 5 điểm
→ Tổng R = 45 điểm

// Tương tự cho các chiều khác:
R = 45 điểm (9 câu chọn 4-5, rất phù hợp)
I = 38 điểm (điểm trung bình)
A = 52 điểm (10 câu đều chọn 5, rất phù hợp)
S = 30 điểm (điểm thấp, không phù hợp)
E = 25 điểm (điểm thấp)
C = 40 điểm (điểm khá)
```

**Điểm tối đa cho mỗi chiều:**
- Nếu có 10 câu/chiều: Tối đa = 10 × 5 = 50 điểm
- Nếu có 15 câu/chiều: Tối đa = 15 × 5 = 75 điểm

### Bước 3: Sắp xếp theo điểm từ cao xuống thấp
```csharp
A = 52 điểm (cao nhất)
R = 45 điểm
C = 40 điểm
I = 38 điểm
S = 30 điểm
E = 25 điểm (thấp nhất)
```

### Bước 4: Lấy 3 chiều cao nhất tạo thành mã Holland
```csharp
Mã Holland = ARC
```

### Bước 5: Tính phần trăm cho mỗi chiều
```csharp
Tổng điểm = 45 + 38 + 52 + 30 + 25 + 40 = 230

A = 52/230 × 100 = 22.6%
R = 45/230 × 100 = 19.6%
C = 40/230 × 100 = 17.4%
I = 38/230 × 100 = 16.5%
S = 30/230 × 100 = 13.0%
E = 25/230 × 100 = 10.9%
```

---

## 💻 Implementation trong Code

### Cấu trúc Database

#### Bảng Questions (Câu hỏi)
```sql
QuestionId: GUID
TestId: GUID
QuestionText: "Tôi thích làm việc với máy móc và công cụ"
QuestionOrder: 1
IsActive: true
```

#### Bảng AnswerOptions (Đáp án)
Mỗi câu hỏi Holland có **5 đáp án** theo thang Likert:

```sql
-- Câu hỏi 1 (thuộc chiều R - Realistic)
OptionId: GUID-1, QuestionId: Q1, OptionText: "Hoàn toàn không đồng ý", PointValue: 1, ScoreDimension: "R"
OptionId: GUID-2, QuestionId: Q1, OptionText: "Không đồng ý", PointValue: 2, ScoreDimension: "R"
OptionId: GUID-3, QuestionId: Q1, OptionText: "Trung lập", PointValue: 3, ScoreDimension: "R"
OptionId: GUID-4, QuestionId: Q1, OptionText: "Đồng ý", PointValue: 4, ScoreDimension: "R"
OptionId: GUID-5, QuestionId: Q1, OptionText: "Hoàn toàn đồng ý", PointValue: 5, ScoreDimension: "R"
```

**Lưu ý quan trọng:**
- Tất cả 5 đáp án của cùng 1 câu hỏi phải có **cùng ScoreDimension**
- PointValue tăng dần từ 1 đến 5
- Người dùng chỉ chọn 1 trong 5 đáp án

### File: `FinAI/src/FinAI.Services/TestService.cs`

#### 1. Hàm tính mã Holland
```csharp
private string CalculateHollandCode(Dictionary<string, int> dimensionScores)
{
    // Danh sách 6 chiều Holland
    var hollandDimensions = new[] { "R", "I", "A", "S", "E", "C" };

    // Sắp xếp theo điểm từ cao xuống thấp
    var sortedDimensions = hollandDimensions
        .Select(dim => new
        {
            Code = dim,
            Score = dimensionScores.GetValueOrDefault(dim, 0)
        })
        .OrderByDescending(x => x.Score)
        .ThenBy(x => x.Code) // Nếu điểm bằng nhau thì sắp xếp theo alphabet
        .ToList();

    // Lấy 3 chiều cao nhất
    var top3 = sortedDimensions.Take(3).Select(x => x.Code);

    // Ghép thành mã Holland (ví dụ: RIA, SAE, IAS...)
    return string.Join("", top3);
}
```

#### 2. Logic xử lý trong SubmitTestAsync
```csharp
// Kiểm tra nếu là bài test Holland
else if ((categoryCode == "HOLLAND" || categoryCode == "CAREER") && dimensionScores.Any())
{
    // Tính mã Holland (lấy 3 chiều có điểm cao nhất)
    resultTypeCode = CalculateHollandCode(dimensionScores);
    
    // Tạo detailed results cho 6 chiều RIASEC
    detailedResults = new List<DimensionDetailDto>();
    
    // Tính tổng điểm để tính phần trăm
    int totalPoints = dimensionScores.Sum(x => x.Value);
    
    // Duyệt qua 6 chiều và tính điểm, phần trăm cho mỗi chiều
    foreach (var dimension in hollandDimensions)
    {
        string code = dimension.Key;
        int score = dimensionScores.GetValueOrDefault(code, 0);
        double percent = Math.Round((double)score / totalPoints * 100, 1);
        
        // Thêm vào kết quả
        detailedResults.Add(new DimensionDetailDto
        {
            TypeCode = code,
            TypeName = name,
            Score = score,
            Percentage = percent,
            // ... các thông tin khác
        });
    }
    
    // Sắp xếp theo điểm từ cao xuống thấp
    detailedResults = detailedResults.OrderByDescending(x => x.Score).ToList();
}
```

---

## 📊 Kết quả trả về

### TestResultViewModel
```json
{
  "sessionId": "guid",
  "resultTypeCode": "ARC",
  "resultSummary": "Mã Holland: ARC (Artistic, Realistic, Conventional)",
  "categoryCode": "HOLLAND",
  "dimensionScores": {
    "R": 45,
    "I": 38,
    "A": 52,
    "S": 30,
    "E": 25,
    "C": 40
  },
  "detailedResults": [
    {
      "typeCode": "A",
      "typeName": "Artistic - Nghệ thuật",
      "score": 52,
      "percentage": 22.6,
      "description": "Người nghệ thuật, sáng tạo...",
      "strengths": ["Sáng tạo và độc đáo", "Thẩm mỹ cao", ...],
      "tools": ["Họa sĩ", "Nhạc sĩ", "Nhà thiết kế", ...]
    },
    {
      "typeCode": "R",
      "typeName": "Realistic - Thực tế",
      "score": 45,
      "percentage": 19.6,
      // ...
    },
    // ... 4 chiều còn lại
  ],
  "personalityType": {
    "typeCode": "ARC",
    "typeName": "Mã Holland: ARC",
    "description": "Bạn có xu hướng mạnh nhất ở nhóm Artistic - Nghệ thuật (22.6%)",
    "careerPaths": ["Họa sĩ", "Nhạc sĩ", "Nhà thiết kế", ...]
  }
}
```

---

## 🎨 Hiển thị trên UI

### Trang Test (test.js)
Hiển thị câu hỏi với 5 radio buttons:

```html
<div class="question">
  <h3>Câu 1: Tôi thích làm việc với máy móc và công cụ</h3>
  <div class="options">
    <label>
      <input type="radio" name="q1" value="option-1">
      <span>1 - Hoàn toàn không đồng ý</span>
    </label>
    <label>
      <input type="radio" name="q1" value="option-2">
      <span>2 - Không đồng ý</span>
    </label>
    <label>
      <input type="radio" name="q1" value="option-3">
      <span>3 - Trung lập</span>
    </label>
    <label>
      <input type="radio" name="q1" value="option-4">
      <span>4 - Đồng ý</span>
    </label>
    <label>
      <input type="radio" name="q1" value="option-5">
      <span>5 - Hoàn toàn đồng ý</span>
    </label>
  </div>
</div>
```

### Trang Result (result.js)
- Hiển thị mã Holland 3 chữ cái (ví dụ: ARC)
- Biểu đồ radar/bar chart cho 6 chiều với phần trăm
- Top 3 chiều nổi bật
- Gợi ý nghề nghiệp dựa trên mã Holland

### Ví dụ hiển thị:
```
🎯 Kết quả của bạn: ARC

📊 Phân tích chi tiết:
┌─────────────────────────────────────┐
│ A - Artistic (Nghệ thuật)    22.6% │ ████████████████████████
│ R - Realistic (Thực tế)      19.6% │ ████████████████████
│ C - Conventional (Truyền thống) 17.4% │ ██████████████████
│ I - Investigative (Nghiên cứu) 16.5% │ █████████████████
│ S - Social (Xã hội)          13.0% │ █████████████
│ E - Enterprising (Doanh nghiệp) 10.9% │ ███████████
└─────────────────────────────────────┘

💼 Nghề nghiệp phù hợp:
- Họa sĩ, Nhà thiết kế đồ họa
- Kiến trúc sư
- Kỹ sư xây dựng
- Nhà thiết kế nội thất
```

---

## 🔍 Lưu ý quan trọng

1. **Thang điểm Likert 5 mức**: Mỗi câu hỏi có 5 đáp án từ 1-5 điểm
2. **Mã Holland có thứ tự**: ARC khác với RCA, CAR...
3. **3 chiều cao nhất**: Luôn lấy 3 chiều có điểm cao nhất
4. **Xử lý điểm bằng nhau**: Nếu 2 chiều có điểm bằng nhau, sắp xếp theo alphabet
5. **Số câu hỏi cân bằng**: Nên có số câu hỏi bằng nhau cho mỗi chiều (ví dụ: 10 câu/chiều = 60 câu tổng)
6. **Database PersonalityTypes**: Có thể lưu thông tin chi tiết cho từng chiều R, I, A, S, E, C
7. **Fallback data**: Nếu không có trong database, dùng helper functions để cung cấp thông tin mặc định

### Ví dụ cấu trúc bài test Holland chuẩn:

```
Tổng số câu hỏi: 60 câu
- 10 câu đo chiều R (Realistic)
- 10 câu đo chiều I (Investigative)
- 10 câu đo chiều A (Artistic)
- 10 câu đo chiều S (Social)
- 10 câu đo chiều E (Enterprising)
- 10 câu đo chiều C (Conventional)

Mỗi câu có 5 đáp án:
1 = Hoàn toàn không đồng ý (1 điểm)
2 = Không đồng ý (2 điểm)
3 = Trung lập (3 điểm)
4 = Đồng ý (4 điểm)
5 = Hoàn toàn đồng ý (5 điểm)

Điểm tối đa mỗi chiều: 10 câu × 5 điểm = 50 điểm
Điểm tối thiểu mỗi chiều: 10 câu × 1 điểm = 10 điểm
```

### Cách tạo câu hỏi trong Admin Panel:

1. **Tạo Test**: Chọn Category = "Holland" hoặc "Career"
2. **Thêm câu hỏi**: Tạo 60 câu hỏi (10 câu/chiều)
3. **Thêm đáp án**: Mỗi câu hỏi có 5 đáp án với:
   - OptionText: "Hoàn toàn không đồng ý" → "Hoàn toàn đồng ý"
   - PointValue: 1 → 5
   - ScoreDimension: R, I, A, S, E, hoặc C (cùng chiều cho cả 5 đáp án)

**Ví dụ:**
```
Câu 1: "Tôi thích sửa chữa đồ điện tử"
→ 5 đáp án, tất cả có ScoreDimension = "R"

Câu 2: "Tôi thích nghiên cứu khoa học"
→ 5 đáp án, tất cả có ScoreDimension = "I"

Câu 3: "Tôi thích vẽ tranh và sáng tác"
→ 5 đáp án, tất cả có ScoreDimension = "A"
```

---

## 📚 Tham khảo

- [Holland Codes (RIASEC) - Wikipedia](https://en.wikipedia.org/wiki/Holland_Codes)
- [Career Key - Holland's Theory](https://www.careerkey.org/fit/personality/holland-personality-types)
- John L. Holland (1997). Making Vocational Choices: A Theory of Vocational Personalities and Work Environments

---

**Ngày cập nhật**: 2026-02-03  
**Phiên bản**: 1.0  
**Tác giả**: FinAI Development Team
