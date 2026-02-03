# Hướng dẫn tạo bài test Holland trong Admin Panel

## 📝 Tổng quan

Bài test Holland chuẩn có:
- **60 câu hỏi** (10 câu cho mỗi chiều RIASEC)
- **5 đáp án/câu** theo thang Likert (1-5 điểm)
- **6 chiều đánh giá**: R, I, A, S, E, C

---

## 🎯 Bước 1: Tạo Test Category (Nếu chưa có)

Vào **Admin Dashboard** → **Test Management** → **Quản Lý Danh Mục**

```
CategoryName: Định Hướng Nghề Nghiệp
CategoryCode: HOLLAND
Description: Bài test Holland (RIASEC) đánh giá tính cách nghề nghiệp
DisplayOrder: 6
```

---

## 🎯 Bước 2: Tạo Test mới

Vào **Admin Dashboard** → **Test Management** → **Create New Test**

```
TestName: Bài Test Holland - Định Hướng Nghề Nghiệp
Category: HOLLAND (hoặc CAREER)
Description: Khám phá tính cách nghề nghiệp và nghề nghiệp phù hợp với bạn
Duration: 20 phút
TotalQuestions: 60
IsActive: ✓
```

---

## 🎯 Bước 3: Thêm câu hỏi (60 câu)

### Chiều R - Realistic (Thực tế) - 10 câu

#### Câu 1
```
QuestionText: Tôi thích làm việc với máy móc và công cụ
QuestionOrder: 1

Đáp án (5 options):
1. OptionText: "Hoàn toàn không đồng ý" | PointValue: 1 | ScoreDimension: R
2. OptionText: "Không đồng ý"           | PointValue: 2 | ScoreDimension: R
3. OptionText: "Trung lập"              | PointValue: 3 | ScoreDimension: R
4. OptionText: "Đồng ý"                 | PointValue: 4 | ScoreDimension: R
5. OptionText: "Hoàn toàn đồng ý"       | PointValue: 5 | ScoreDimension: R
```

#### Câu 2
```
QuestionText: Tôi thích sửa chữa đồ điện tử hoặc đồ cơ khí
QuestionOrder: 2

Đáp án (5 options - giống cấu trúc câu 1, ScoreDimension: R)
```

#### Câu 3-10
```
Câu 3: Tôi thích làm việc ngoài trời
Câu 4: Tôi thích lắp ráp và xây dựng
Câu 5: Tôi thích làm việc với tay
Câu 6: Tôi thích vận hành máy móc
Câu 7: Tôi thích công việc kỹ thuật
Câu 8: Tôi thích làm việc với động vật
Câu 9: Tôi thích hoạt động thể chất
Câu 10: Tôi thích làm việc với vật liệu cụ thể

(Tất cả đều có 5 đáp án với ScoreDimension: R)
```

---

### Chiều I - Investigative (Nghiên cứu) - 10 câu

#### Câu 11-20
```
Câu 11: Tôi thích giải quyết các vấn đề phức tạp
Câu 12: Tôi thích nghiên cứu và tìm hiểu kiến thức mới
Câu 13: Tôi thích làm thí nghiệm khoa học
Câu 14: Tôi thích phân tích dữ liệu
Câu 15: Tôi thích đọc sách khoa học
Câu 16: Tôi thích tìm hiểu cách mọi thứ hoạt động
Câu 17: Tôi thích làm việc độc lập
Câu 18: Tôi thích suy nghĩ về các ý tưởng trừu tượng
Câu 19: Tôi thích quan sát và phân tích
Câu 20: Tôi thích giải các bài toán logic

(Tất cả đều có 5 đáp án với ScoreDimension: I)
```

---

### Chiều A - Artistic (Nghệ thuật) - 10 câu

#### Câu 21-30
```
Câu 21: Tôi thích vẽ tranh hoặc thiết kế
Câu 22: Tôi thích sáng tác âm nhạc hoặc viết lách
Câu 23: Tôi thích thể hiện bản thân qua nghệ thuật
Câu 24: Tôi thích làm việc sáng tạo
Câu 25: Tôi thích trang trí và thiết kế không gian
Câu 26: Tôi thích biểu diễn trước đám đông
Câu 27: Tôi thích làm việc tự do không bị ràng buộc
Câu 28: Tôi thích tạo ra những thứ độc đáo
Câu 29: Tôi thích nhiếp ảnh hoặc làm phim
Câu 30: Tôi thích thời trang và thẩm mỹ

(Tất cả đều có 5 đáp án với ScoreDimension: A)
```

---

### Chiều S - Social (Xã hội) - 10 câu

#### Câu 31-40
```
Câu 31: Tôi thích giúp đỡ người khác
Câu 32: Tôi thích dạy học và chia sẻ kiến thức
Câu 33: Tôi thích làm việc nhóm
Câu 34: Tôi thích chăm sóc người bệnh hoặc người già
Câu 35: Tôi thích tư vấn và lắng nghe người khác
Câu 36: Tôi thích tổ chức sự kiện cộng đồng
Câu 37: Tôi thích làm việc với trẻ em
Câu 38: Tôi thích giao tiếp và kết nối với mọi người
Câu 39: Tôi thích giải quyết xung đột
Câu 40: Tôi thích làm tình nguyện

(Tất cả đều có 5 đáp án với ScoreDimension: S)
```

---

### Chiều E - Enterprising (Doanh nghiệp) - 10 câu

#### Câu 41-50
```
Câu 41: Tôi thích lãnh đạo và quản lý người khác
Câu 42: Tôi thích thuyết phục và đàm phán
Câu 43: Tôi thích bán hàng và marketing
Câu 44: Tôi thích cạnh tranh và đạt mục tiêu
Câu 45: Tôi thích khởi nghiệp và kinh doanh
Câu 46: Tôi thích đưa ra quyết định quan trọng
Câu 47: Tôi thích làm việc trong môi trường năng động
Câu 48: Tôi thích tổ chức và điều hành dự án
Câu 49: Tôi thích gặp gỡ khách hàng và đối tác
Câu 50: Tôi thích chấp nhận rủi ro để đạt thành công

(Tất cả đều có 5 đáp án với ScoreDimension: E)
```

---

### Chiều C - Conventional (Truyền thống) - 10 câu

#### Câu 51-60
```
Câu 51: Tôi thích làm việc với số liệu và dữ liệu
Câu 52: Tôi thích tổ chức và sắp xếp
Câu 53: Tôi thích làm việc theo quy trình rõ ràng
Câu 54: Tôi thích kiểm tra và đối chiếu thông tin
Câu 55: Tôi thích làm việc văn phòng
Câu 56: Tôi thích ghi chép và lưu trữ tài liệu
Câu 57: Tôi thích làm việc chính xác và tỉ mỉ
Câu 58: Tôi thích quản lý ngân sách và tài chính
Câu 59: Tôi thích làm việc trong môi trường có cấu trúc
Câu 60: Tôi thích tuân thủ quy định và tiêu chuẩn

(Tất cả đều có 5 đáp án với ScoreDimension: C)
```

---

## 🎯 Bước 4: Kiểm tra cấu trúc

### Checklist trước khi publish:

- [ ] Tổng số câu hỏi: 60 câu
- [ ] Mỗi chiều có đúng 10 câu
- [ ] Mỗi câu có đúng 5 đáp án
- [ ] PointValue của 5 đáp án: 1, 2, 3, 4, 5
- [ ] ScoreDimension của 5 đáp án trong cùng 1 câu phải giống nhau
- [ ] Phân bố chiều:
  - R: 10 câu (câu 1-10)
  - I: 10 câu (câu 11-20)
  - A: 10 câu (câu 21-30)
  - S: 10 câu (câu 31-40)
  - E: 10 câu (câu 41-50)
  - C: 10 câu (câu 51-60)

---

## 🎯 Bước 5: Thêm thông tin PersonalityTypes (Optional)

Vào **Admin Dashboard** → **Personality Type Management**

Tạo 6 PersonalityType cho Holland:

### Type 1: R - Realistic
```
CategoryId: HOLLAND
TypeCode: R
TypeName: Realistic - Thực tế
Description: Người thực tế, thích làm việc với tay, máy móc, công cụ...
Strengths: ["Kỹ năng thực hành tốt", "Khéo léo với công cụ", ...]
CareerPaths: ["Kỹ sư cơ khí", "Thợ điện", "Kiến trúc sư xây dựng", ...]
```

### Type 2: I - Investigative
```
CategoryId: HOLLAND
TypeCode: I
TypeName: Investigative - Nghiên cứu
Description: Người nghiên cứu, thích tư duy, phân tích...
Strengths: ["Tư duy phân tích mạnh", "Khả năng nghiên cứu sâu", ...]
CareerPaths: ["Nhà khoa học", "Bác sĩ", "Dược sĩ", ...]
```

### Type 3-6: A, S, E, C
(Tương tự như trên)

---

## 📊 Kết quả mong đợi

Sau khi người dùng hoàn thành bài test:

```
Kết quả: ARC

Phân tích chi tiết:
A (Artistic)      - 48/50 điểm (96%) ⭐⭐⭐
R (Realistic)     - 45/50 điểm (90%) ⭐⭐⭐
C (Conventional)  - 42/50 điểm (84%) ⭐⭐
I (Investigative) - 35/50 điểm (70%) ⭐
S (Social)        - 28/50 điểm (56%)
E (Enterprising)  - 22/50 điểm (44%)

Nghề nghiệp phù hợp:
- Kiến trúc sư
- Nhà thiết kế đồ họa
- Kỹ sư xây dựng
- Nhà thiết kế nội thất
```

---

## 💡 Tips

1. **Trộn câu hỏi**: Không nên nhóm 10 câu cùng chiều liền nhau, nên xen kẽ để tránh bias
2. **Ngôn ngữ rõ ràng**: Câu hỏi nên ngắn gọn, dễ hiểu
3. **Tránh câu hỏi phủ định**: "Tôi không thích..." có thể gây nhầm lẫn
4. **Cân bằng độ khó**: Mỗi chiều nên có câu dễ và câu khó
5. **Test thử**: Làm thử bài test để kiểm tra logic tính điểm

---

## 🔧 Troubleshooting

### Vấn đề: Kết quả không hiển thị mã Holland

**Nguyên nhân**: ScoreDimension không được set đúng

**Giải pháp**: 
- Kiểm tra tất cả AnswerOptions có ScoreDimension = R, I, A, S, E, hoặc C
- Không để trống ScoreDimension
- Không dùng giá trị khác ngoài 6 chữ cái trên

### Vấn đề: Điểm không cân bằng giữa các chiều

**Nguyên nhân**: Số câu hỏi không đều giữa các chiều

**Giải pháp**:
- Đảm bảo mỗi chiều có đúng 10 câu
- Kiểm tra lại ScoreDimension của từng câu

---

**Ngày cập nhật**: 2026-02-03  
**Phiên bản**: 1.0  
**Tác giả**: FinAI Development Team
