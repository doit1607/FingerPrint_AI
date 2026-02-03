# Template CSV Import cho bài test Holland

## 📋 Cấu trúc file CSV

File CSV cần có các cột sau:

### Cột bắt buộc:
1. **QuestionText** - Nội dung câu hỏi
2. **QuestionType** - Loại câu hỏi (mặc định: "SingleChoice")
3. **IsRequired** - Bắt buộc trả lời (true/false)
4. **QuestionCategory** - Chiều RIASEC (R, I, A, S, E, C)

### Cột đáp án (5 đáp án cho Holland):
- **OptionA** - Nội dung đáp án A
- **OptionValueA** - Giá trị đáp án A (không dùng cho Holland, để trống)
- **PointValueA** - Điểm đáp án A (1)
- **ScoreDimensionA** - Chiều điểm A (R, I, A, S, E, C)

- **OptionB** - Nội dung đáp án B
- **OptionValueB** - Giá trị đáp án B (không dùng, để trống)
- **PointValueB** - Điểm đáp án B (2)
- **ScoreDimensionB** - Chiều điểm B (R, I, A, S, E, C)

- **OptionC** - Nội dung đáp án C
- **OptionValueC** - Giá trị đáp án C (không dùng, để trống)
- **PointValueC** - Điểm đáp án C (3)
- **ScoreDimensionC** - Chiều điểm C (R, I, A, S, E, C)

- **OptionD** - Nội dung đáp án D
- **OptionValueD** - Giá trị đáp án D (không dùng, để trống)
- **PointValueD** - Điểm đáp án D (4)
- **ScoreDimensionD** - Chiều điểm D (R, I, A, S, E, C)

- **OptionE** - Nội dung đáp án E (MỚI - cho Holland)
- **OptionValueE** - Giá trị đáp án E (không dùng, để trống)
- **PointValueE** - Điểm đáp án E (5)
- **ScoreDimensionE** - Chiều điểm E (R, I, A, S, E, C)

---

## 📝 Ví dụ file CSV cho Holland

```csv
QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionValueA,PointValueA,ScoreDimensionA,OptionB,OptionValueB,PointValueB,ScoreDimensionB,OptionC,OptionValueC,PointValueC,ScoreDimensionC,OptionD,OptionValueD,PointValueD,ScoreDimensionD,OptionE,OptionValueE,PointValueE,ScoreDimensionE
Tôi thích làm việc với máy móc và công cụ,SingleChoice,true,R,Hoàn toàn không đồng ý,,1,R,Không đồng ý,,2,R,Trung lập,,3,R,Đồng ý,,4,R,Hoàn toàn đồng ý,,5,R
Tôi thích nghiên cứu và tìm hiểu kiến thức mới,SingleChoice,true,I,Hoàn toàn không đồng ý,,1,I,Không đồng ý,,2,I,Trung lập,,3,I,Đồng ý,,4,I,Hoàn toàn đồng ý,,5,I
Tôi thích vẽ tranh và sáng tạo nghệ thuật,SingleChoice,true,A,Hoàn toàn không đồng ý,,1,A,Không đồng ý,,2,A,Trung lập,,3,A,Đồng ý,,4,A,Hoàn toàn đồng ý,,5,A
Tôi thích giúp đỡ và chăm sóc người khác,SingleChoice,true,S,Hoàn toàn không đồng ý,,1,S,Không đồng ý,,2,S,Trung lập,,3,S,Đồng ý,,4,S,Hoàn toàn đồng ý,,5,S
Tôi thích lãnh đạo và quản lý người khác,SingleChoice,true,E,Hoàn toàn không đồng ý,,1,E,Không đồng ý,,2,E,Trung lập,,3,E,Đồng ý,,4,E,Hoàn toàn đồng ý,,5,E
Tôi thích làm việc với số liệu và dữ liệu,SingleChoice,true,C,Hoàn toàn không đồng ý,,1,C,Không đồng ý,,2,C,Trung lập,,3,C,Đồng ý,,4,C,Hoàn toàn đồng ý,,5,C
```

---

## 🔑 Lưu ý quan trọng:

### 1. **QuestionCategory và ScoreDimension phải giống nhau**
   - Nếu QuestionCategory = "R" → Tất cả ScoreDimensionA, B, C, D, E = "R"
   - Nếu QuestionCategory = "I" → Tất cả ScoreDimensionA, B, C, D, E = "I"
   - Và tương tự cho A, S, E, C

### 2. **PointValue phải theo thứ tự 1-5**
   - PointValueA = 1 (Hoàn toàn không đồng ý)
   - PointValueB = 2 (Không đồng ý)
   - PointValueC = 3 (Trung lập)
   - PointValueD = 4 (Đồng ý)
   - PointValueE = 5 (Hoàn toàn đồng ý)

### 3. **OptionValue để trống**
   - Cột OptionValueA, OptionValueB, OptionValueC, OptionValueD, OptionValueE không dùng cho Holland
   - Có thể để trống hoặc bỏ qua

### 4. **Nội dung đáp án cố định**
   - Nên dùng cùng 5 đáp án cho tất cả câu hỏi:
     1. Hoàn toàn không đồng ý
     2. Không đồng ý
     3. Trung lập
     4. Đồng ý
     5. Hoàn toàn đồng ý

---

## 📊 So sánh với VARK

### VARK (4 đáp án):
```csv
QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionValueA,PointValueA,ScoreDimensionA,OptionB,OptionValueB,PointValueB,ScoreDimensionB,OptionC,OptionValueC,PointValueC,ScoreDimensionC,OptionD,OptionValueD,PointValueD,ScoreDimensionD
Khi học một kỹ năng mới bạn thích,SingleChoice,true,VARK,Xem video hướng dẫn,,1,V,Nghe giảng viên giải thích,,1,A,Đọc tài liệu chi tiết,,1,R,Thực hành trực tiếp,,1,K
```

**Khác biệt:**
- VARK: 4 đáp án (A, B, C, D), mỗi đáp án khác ScoreDimension (V, A, R, K)
- HOLLAND: 5 đáp án (A, B, C, D, E), tất cả cùng ScoreDimension

---

## 🎯 Template Excel/Google Sheets

Bạn có thể tạo file Excel với cấu trúc sau, sau đó export sang CSV:

| QuestionText | QuestionType | IsRequired | QuestionCategory | OptionA | OptionValueA | PointValueA | ScoreDimensionA | OptionB | OptionValueB | PointValueB | ScoreDimensionB | OptionC | OptionValueC | PointValueC | ScoreDimensionC | OptionD | OptionValueD | PointValueD | ScoreDimensionD | OptionE | OptionValueE | PointValueE | ScoreDimensionE |
|--------------|--------------|------------|------------------|---------|--------------|-------------|-----------------|---------|--------------|-------------|-----------------|---------|--------------|-------------|-----------------|---------|--------------|-------------|-----------------|---------|--------------|-------------|-----------------|
| Tôi thích làm việc với máy móc | SingleChoice | true | R | Hoàn toàn không đồng ý | | 1 | R | Không đồng ý | | 2 | R | Trung lập | | 3 | R | Đồng ý | | 4 | R | Hoàn toàn đồng ý | | 5 | R |

---

## 📥 Cách import:

1. Tạo file CSV theo template trên
2. Vào Admin Dashboard → Test Management
3. Chọn test Holland cần import
4. Click nút "Import Questions"
5. Chọn file CSV
6. Hệ thống sẽ tự động:
   - Xóa tất cả câu hỏi cũ
   - Import câu hỏi mới từ CSV
   - Tạo 5 đáp án cho mỗi câu hỏi

---

**Ngày cập nhật**: 2026-02-03  
**Phiên bản**: 1.0  
**Tác giả**: FinAI Development Team
