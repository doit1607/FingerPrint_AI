# Test Session Persistence & Validation

## Tổng quan
Implement tính năng lưu phiên làm bài test vào localStorage và validation bắt buộc trả lời hết câu hỏi.

## Tính năng đã implement

### 1. Auto-save Progress vào localStorage

**Cơ chế lưu**:
- Tự động lưu mỗi khi user chọn câu trả lời
- Auto-save mỗi 5 giây
- Lưu khi user chuyển câu hỏi

**Dữ liệu được lưu**:
```javascript
{
    testId: "guid",
    currentQuestion: 5,
    answers: {
        0: 2,  // Question index: Answer index
        1: 1,
        2: 3,
        ...
    },
    startTime: 1234567890,
    lastSaved: 1234567890
}
```

**Storage Key**: `test_session_{testId}`

### 2. Restore Progress khi quay lại

**Flow**:
1. User vào trang test
2. Kiểm tra localStorage có session chưa hoàn thành
3. Hiển thị prompt hỏi có muốn tiếp tục không:
   ```
   📝 Bạn có một phiên làm bài chưa hoàn thành!
   
   • Đã trả lời: 15/60 câu
   • Lưu lần cuối: 5 phút trước
   
   Bạn có muốn tiếp tục làm bài?
   ```
4. Nếu YES: Khôi phục progress (câu hỏi hiện tại, câu trả lời, timer)
5. Nếu NO: Xóa session và bắt đầu mới

### 3. Validation bắt buộc trả lời hết

**Submit Button States**:

**Chưa trả lời hết** (Disabled state):
- Background: Màu xám
- Icon: 🔒 Lock
- Text: "Trả lời hết X câu còn lại"
- Cursor: not-allowed
- Không thể click

**Đã trả lời hết** (Ready state):
- Background: Gradient xanh lá
- Icon: ✅ Check circle
- Text: "Xem kết quả"
- Animation: Pulse effect
- Có thể click

**Validation khi click Submit**:
```javascript
if (unanswered > 0) {
    alert('⚠️ Bạn phải trả lời hết câu hỏi!');
    // Tự động chuyển đến câu đầu tiên chưa trả lời
    goToQuestion(firstUnanswered);
    return;
}
```

### 4. Prevent Accidental Leave

**beforeunload Event**:
- Cảnh báo khi user cố rời khỏi trang
- Chỉ hiện khi còn câu chưa trả lời
- Message: "Bạn có chắc muốn rời khỏi? Tiến trình làm bài của bạn đã được lưu."

### 5. Clear Progress sau khi Submit

Tự động xóa localStorage sau khi submit thành công để tránh conflict khi làm lại test.

## Files đã sửa

### JavaScript
**File**: `FinAI/src/FinAI.WebPortal/wwwroot/js/test.js`

**Thêm functions**:
- `saveProgress()` - Lưu vào localStorage
- `loadProgress()` - Load từ localStorage
- `clearProgress()` - Xóa localStorage
- `showRestorePrompt()` - Hiển thị prompt khôi phục
- `getTimeAgo()` - Format thời gian

**Sửa functions**:
- `initTest()` - Thêm logic restore progress
- `selectAnswer()` - Thêm auto-save
- `submitTest()` - Thêm validation và clear progress
- `updateStats()` - Cập nhật submit button state

**Thêm event listeners**:
- Auto-save interval (5 seconds)
- beforeunload warning

### CSS
**File**: `FinAI/src/FinAI.WebPortal/wwwroot/css/user-test-detail.css`

**Thêm styles**:
```css
.btn-submit-sidebar {
    /* Default: Disabled state - Gray */
    background: linear-gradient(135deg, #6b7280, #4b5563);
    cursor: not-allowed;
}

.btn-submit-sidebar.ready {
    /* Ready state - Green with pulse */
    background: linear-gradient(135deg, #10b981, #059669);
    cursor: pointer;
    animation: pulse 2s infinite;
}

@keyframes pulse {
    /* Pulse animation */
}
```

## User Experience Flow

### Scenario 1: Làm bài liên tục
1. User bắt đầu test
2. Trả lời câu hỏi → Auto-save
3. Submit button disabled cho đến khi trả lời hết
4. Trả lời câu cuối → Button chuyển sang ready (xanh, pulse)
5. Click submit → Xem kết quả

### Scenario 2: Làm dở rồi thoát
1. User làm 20/60 câu
2. Đóng tab/browser → Progress đã lưu
3. Quay lại sau → Prompt hỏi tiếp tục
4. Chọn YES → Tiếp tục từ câu 20
5. Hoàn thành và submit

### Scenario 3: Làm lại từ đầu
1. User có session cũ
2. Quay lại → Prompt hỏi tiếp tục
3. Chọn NO → Xóa session, bắt đầu mới
4. Làm bài từ đầu

### Scenario 4: Cố submit khi chưa xong
1. User trả lời 50/60 câu
2. Click submit button (vẫn disabled)
3. Alert: "Bạn phải trả lời hết 60 câu hỏi!"
4. Tự động chuyển đến câu đầu tiên chưa trả lời
5. User tiếp tục làm

## Technical Details

### localStorage Structure
```javascript
// Key format
"test_session_{testId}"

// Example
"test_session_a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### Data Persistence
- Lưu trữ: Browser localStorage
- Scope: Per test (mỗi test có key riêng)
- Lifetime: Cho đến khi clear hoặc submit
- Size: ~1-5KB per session

### Browser Compatibility
- localStorage: IE8+, All modern browsers
- beforeunload: All browsers
- JSON.stringify/parse: All modern browsers

## Testing Checklist

- [ ] Trả lời 1 câu → Reload → Progress được restore
- [ ] Trả lời 50% → Đóng tab → Mở lại → Prompt hiện đúng
- [ ] Chọn "Tiếp tục" → Câu hỏi và câu trả lời đúng
- [ ] Chọn "Bắt đầu mới" → Session bị xóa
- [ ] Submit khi chưa xong → Alert và chuyển câu
- [ ] Submit khi đã xong → Thành công và clear session
- [ ] Button disabled khi chưa xong
- [ ] Button ready (xanh, pulse) khi đã xong
- [ ] beforeunload warning khi rời trang
- [ ] Timer được restore đúng
- [ ] Stats (đã trả lời/còn lại) cập nhật đúng

## Notes

- localStorage có giới hạn ~5-10MB tùy browser
- Session không sync giữa các devices
- Clear cache sẽ mất session
- Private/Incognito mode có localStorage riêng
- Session tự động clear sau submit thành công
