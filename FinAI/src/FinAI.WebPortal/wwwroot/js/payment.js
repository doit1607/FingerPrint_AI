// ==================== PAYMENT PAGE JAVASCRIPT ====================
const promoCodes = {
    'HIFIVE10': { discount: 0.10, description: 'Giảm 10%' },
    'FIRST50': { discount: 50000, description: 'Giảm 50.000đ cho khách hàng mới' },
    'STUDENT20': { discount: 0.20, description: 'Giảm 20% cho học sinh sinh viên' }
};

const bankingConfig = {
    bankId: "VCB",
    bankName: "Vietcombank",
    accountNo: "9948447312",
    accountName: "Pham Viet Hoang",
    template: "compact2"
};

const momoConfig = {
    phone: "0358682635",
    name: "Phạm Shrek",
    qrImage: "/assets/img/slides/image2.jpg" // Đường dẫn ảnh QR tĩnh của bạn
};

let currentDiscount = 0;
let basePrice = 0;

// Sinh mã giao dịch ngẫu nhiên (Ví dụ: HF123456)
let currentTransactionCode = "HF" + Math.floor(100000 + Math.random() * 900000);

document.addEventListener('DOMContentLoaded', function () {
    // 1. Animation
    document.querySelectorAll('.reveal, .reveal-scale').forEach(el => {
        el.style.opacity = '1';
        el.style.transform = 'none';
        el.classList.add('active');
    });

    // 2. Lấy giá tiền gốc từ HTML
    initializePage();

    // 3. Gán sự kiện
    setupEventListeners();

    // 4. Vẽ QR Code lần đầu
    updateQRCode();
});

function initializePage() {
    const basePriceElement = document.getElementById('basePrice');
    if (basePriceElement) {
        // Lấy giá từ attribute data-price
        const priceData = basePriceElement.getAttribute('data-price');
        basePrice = parseFloat(priceData) || 0;
    }

    // Mặc định chọn Bank
    const bankInfo = document.getElementById('bankInfo');
    if (bankInfo) bankInfo.classList.add('active');
}

function updateQRCode() {
    // A. Cập nhật Text Nội dung (Transaction Code)
    const contentElements = document.querySelectorAll('.qr-content');
    contentElements.forEach(el => {
        if (el) el.textContent = currentTransactionCode;
    });

    // B. Tính tiền
    const amount = Math.max(0, basePrice - currentDiscount);

    // C. Lấy phương thức
    const methodEl = document.querySelector('input[name="paymentMethod"]:checked');
    const method = methodEl ? methodEl.value : 'bank';

    // D. XỬ LÝ HIỂN THỊ
    if (method === 'bank') {
        // ... (Code Bank giữ nguyên) ...
        const elBankName = document.getElementById('displayBankName');
        const elAccNo = document.getElementById('displayAccountNo');
        const elAccName = document.getElementById('displayAccountName');

        if (elBankName) elBankName.textContent = bankingConfig.bankName;
        if (elAccNo) elAccNo.textContent = bankingConfig.accountNo;
        if (elAccName) elAccName.textContent = bankingConfig.accountName;

        const qrUrl = `https://img.vietqr.io/image/${bankingConfig.bankId}-${bankingConfig.accountNo}-${bankingConfig.template}.png?amount=${amount}&addInfo=${currentTransactionCode}`;
        const imgBank = document.getElementById('bankQrImage');
        if (imgBank) imgBank.src = qrUrl;
    }
    else if (method === 'momo') {
        // --- XỬ LÝ MOMO ---

        // 1. Điền thông tin Text
        const elMomoPhone = document.getElementById('displayMomoPhone');
        const elMomoName = document.getElementById('displayMomoName');

        if (elMomoPhone) elMomoPhone.textContent = momoConfig.phone;
        if (elMomoName) elMomoName.textContent = momoConfig.name;

        // 2. Điền ảnh QR
        const imgMomo = document.getElementById('momoQrImage');
        if (imgMomo) {
            // MoMo cá nhân thường dùng ảnh QR tĩnh
            // Nếu bạn muốn tạo link chuyển tiền nhanh, có thể dùng link sâu (deep link) nhưng khó hiển thị trên PC
            imgMomo.src = momoConfig.qrImage;
        }
    }
}

// Hàm hỗ trợ copy số tài khoản (Optional)
function copyToClipboard(elementId) {
    const text = document.getElementById(elementId).textContent;
    navigator.clipboard.writeText(text).then(() => {
        alert("Đã sao chép: " + text);
    });
}

function setupEventListeners() {
    const paymentMethods = document.querySelectorAll('input[name="paymentMethod"]');
    paymentMethods.forEach(method => {
        method.addEventListener('change', handlePaymentMethodChange);
    });
}

function handlePaymentMethodChange(e) {
    const bankInfo = document.getElementById('bankInfo');
    const momoInfo = document.getElementById('momoInfo');

    bankInfo.classList.remove('active');
    if (momoInfo) momoInfo.classList.remove('active');

    if (e.target.value === 'bank') {
        bankInfo.classList.add('active');
    } else if (e.target.value === 'momo') {
        if (momoInfo) momoInfo.classList.add('active');
    }

    // Cập nhật lại QR khi đổi phương thức
    updateQRCode();
}

function applyPromo() {
    const promoInput = document.getElementById('promoCode');
    const code = promoInput.value.trim().toUpperCase();
    if (!code) return; // Simple check

    if (promoCodes[code]) {
        const promo = promoCodes[code];
        if (typeof promo.discount === 'number' && promo.discount < 1) {
            currentDiscount = basePrice * promo.discount;
        } else {
            currentDiscount = promo.discount;
        }
        updatePricing();
        alert(`Đã áp dụng mã: ${promo.description}`);
    } else {
        alert('Mã giảm giá không hợp lệ');
    }
}

function showPromoMessage(message, type) {
    const promoMessage = document.getElementById('promoMessage');
    promoMessage.textContent = message;
    promoMessage.className = `promo-message ${type}`;
}

function updatePricing() {
    const processingFee = 0;
    const total = basePrice + processingFee - currentDiscount;

    // Cập nhật hiển thị giá
    document.getElementById('basePrice').textContent = formatCurrency(basePrice);
    document.getElementById('totalPrice').textContent = formatCurrency(total);

    // Cập nhật lại QR theo giá mới
    updateQRCode();
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount).replace('₫', 'đ');
}

function isValidPhone(phone) {
    const phoneRegex = /(84|0[3|5|7|8|9])+([0-9]{8})\b/;
    return phoneRegex.test(phone);
}

function isValidEmail(email) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

async function handlePayment() {
    const btn = document.querySelector('.submit-payment-btn');
    const originalText = btn.innerHTML;

    // 1. Validate Form
    const fullName = document.getElementById('fullName').value.trim();
    const phone = document.getElementById('phone').value.trim();
    const email = document.getElementById('email').value.trim();
    const serviceId = document.getElementById('serviceId').value;
    const paymentMethod = document.querySelector('input[name="paymentMethod"]:checked').value;

    if (!fullName || !phone || !email) {
        alert("Vui lòng điền đầy đủ thông tin khách hàng.");
        return;
    }

    // 2. Gửi dữ liệu lên Server
    const payload = {
        serviceId: parseInt(serviceId),
        fullName: fullName,
        phone: phone,
        email: email,
        paymentMethod: paymentMethod,
        amount: basePrice - currentDiscount,

        // Gửi mã giao dịch để Server lưu vào ghi chú
        notes: `Mã GD: ${currentTransactionCode}`,
        transactionCode: currentTransactionCode, // Gửi thêm trường này nếu Controller cần

        promoCode: document.getElementById('promoCode')?.value || null
    };

    try {
        btn.disabled = true;
        btn.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';

        const response = await fetch('/Payment/Process', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        const result = await response.json();

        if (result.success) {
            // Đã tạo đơn thành công
            // Chuyển hướng sang trang Success để hệ thống tự động check tiếp
            window.location.href = `/Payment/Success?id=${result.paymentId}`;
        } else {
            alert(result.message || 'Có lỗi xảy ra');
        }

    } catch (error) {
        console.error("Payment Error:", error);
        alert("Lỗi kết nối server.");
    } finally {
        btn.disabled = false;
        btn.innerHTML = originalText;
    }
}

let checkInterval;

function startCheckingPaymentStatus(paymentId) {
    checkInterval = setInterval(async () => {
        try {
            const response = await fetch(`/Payment/CheckStatus?paymentId=${paymentId}`);
            const data = await response.json();

            if (data.status === 'Completed') {
                clearInterval(checkInterval);
                showNotification("Thanh toán thành công! Gói dịch vụ đã được kích hoạt.", 'success');
                setTimeout(() => {
                    window.location.href = `/Payment/Success?id=${paymentId}`;
                }, 1500);
            }
        } catch (error) {
            console.error("Lỗi kiểm tra trạng thái", error);
        }
    }, 3000);
}

function showNotification(message, type) {
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.innerHTML = `
        <i class="bi bi-${type === 'error' ? 'x-circle' : 'check-circle'}"></i>
        <span>${message}</span>
    `;

    document.body.appendChild(notification);

    if (!document.getElementById('notification-styles')) {
        const style = document.createElement('style');
        style.id = 'notification-styles';
        style.textContent = `
            .notification {
                position: fixed;
                top: 100px;
                right: 2rem;
                padding: 1rem 1.5rem;
                border-radius: 15px;
                display: flex;
                align-items: center;
                gap: 1rem;
                font-size: 1rem;
                z-index: 9999;
                animation: slideInRight 0.3s ease, fadeOut 0.3s ease 2.7s;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.3);
            }
            
            .notification.error {
                background: rgba(239, 68, 68, 0.95);
                color: white;
                border: 1px solid rgba(239, 68, 68, 0.5);
            }
            
            .notification.success {
                background: rgba(16, 185, 129, 0.95);
                color: white;
                border: 1px solid rgba(16, 185, 129, 0.5);
            }
            
            .notification i {
                font-size: 1.3rem;
            }
            
            @keyframes slideInRight {
                from {
                    transform: translateX(400px);
                    opacity: 0;
                }
                to {
                    transform: translateX(0);
                    opacity: 1;
                }
            }
            
            @keyframes fadeOut {
                to {
                    opacity: 0;
                    transform: translateX(400px);
                }
            }
        `;
        document.head.appendChild(style);
    }

    setTimeout(() => {
        notification.remove();
    }, 3000);
}