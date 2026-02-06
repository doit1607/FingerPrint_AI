# Currency Display Fix - VND instead of $

## Vấn đề
Một số trang hiển thị ký hiệu $ thay vì VND cho tiền Việt.

## Giải pháp đã thực hiện

### 1. Subscription Management View
**File**: `FinAI/src/FinAI.WebPortal/Views/SubscriptionManagement/Subscriptions.cshtml`

**Thay đổi**:
```html
<!-- Trước -->
<h3 id="totalRevenue">$0</h3>
<h3 id="monthlyRevenue">$0</h3>

<!-- Sau -->
<h3 id="totalRevenue">0 VND</h3>
<h3 id="monthlyRevenue">0 VND</h3>
```

### 2. JavaScript Currency Formatting
**File**: `FinAI/src/FinAI.WebPortal/wwwroot/js/admin-subscriptions.js`

Đã có hàm `formatCurrency` sử dụng `Intl.NumberFormat` với locale 'vi-VN':
```javascript
function formatCurrency(amount, currency = 'VND') {
    if (currency === 'VND') {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount);
    }
    return `${amount.toFixed(2)}`;
}
```

Hàm này sẽ format số tiền theo chuẩn Việt Nam: `1.000.000 ₫`

### 3. Payment Page
**File**: `FinAI/src/FinAI.WebPortal/Views/Payment/Index.cshtml`

View đã hiển thị đúng currency từ model:
```html
<span class="price-value">@Model.Service.Price.ToString("N0")</span>
<span class="price-currency">@Model.Service.Currency</span>
```

**File**: `FinAI/src/FinAI.WebPortal/wwwroot/js/payment.js`

Đã có hàm format VND:
```javascript
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { 
        style: 'currency', 
        currency: 'VND' 
    }).format(amount).replace('₫', 'đ');
}
```

### 4. Service Page
**File**: `FinAI/src/FinAI.WebPortal/wwwroot/js/service.js`

Service cards hiển thị currency từ API:
```javascript
<div class="price-amount">${service.price}</div>
<div class="price-unit">${service.unit}</div>
```

Với `service.unit = service.currency || 'VNĐ'`

## Kết quả

Tất cả các trang giờ sẽ hiển thị:
- ✅ **Payment**: Giá dịch vụ với VND
- ✅ **Service**: Giá các gói với VND/VNĐ
- ✅ **Subscription Management**: Total Revenue và Monthly Revenue với VND
- ✅ **Payment History**: Số tiền với format VND

## Format hiển thị

- **Số nguyên**: `1.000.000 VND` hoặc `1.000.000 ₫`
- **Trong bảng**: Sử dụng `Intl.NumberFormat('vi-VN')` để format theo chuẩn Việt Nam
- **Currency symbol**: VND, VNĐ, hoặc ₫ tùy context

## Testing

Kiểm tra các trang sau:
1. `/Service/Index` - Giá các gói dịch vụ
2. `/Payment/Index?serviceId=xxx` - Trang thanh toán
3. `/Admin/Subscriptions` - Quản lý subscription (Total Revenue, Monthly Revenue)
4. Bảng Payment History trong Subscription Management

Tất cả phải hiển thị VND thay vì $.
