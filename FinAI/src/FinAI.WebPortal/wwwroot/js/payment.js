// ==================== CONFIGURATIONS ====================
// Lấy dữ liệu từ Server (được gán ở View)
// Nếu chưa có (đề phòng lỗi), gán giá trị mặc định

function showToast(type, title, message, duration = 3000) {
    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;

    let icon = '✅';
    if (type === 'error') icon = '❌';
    else if (type === 'info') icon = 'ℹ️';

    toast.innerHTML = `
        <div class="toast-content">
            <div class="toast-title">${title}</div>
            <div class="toast-message">${message}</div>
        </div>
        <button class="toast-close" onclick="closeToast(this)">×</button>
    `;

    container.appendChild(toast);

    setTimeout(() => {
        closeToast(toast.querySelector('.toast-close'));
    }, duration);
}

function closeToast(btn) {
    const toast = btn.closest('.toast');
    if (!toast) return;
    toast.classList.add('hiding');
    setTimeout(() => toast.remove(), 300);
}

if (typeof serverConfig === 'undefined') {
    var serverConfig = { paymentId: 0, transactionCode: "ERROR", amount: 0 };
}

const promoCodes = {
    'HIFIVE10': { discount: 0.10, description: 'Giảm 10%' },
    'FIRST50': { discount: 50000, description: 'Giảm 50.000đ cho khách hàng mới' },
    'STUDENT20': { discount: 0.20, description: 'Giảm 20% cho học sinh sinh viên' }
};

const bankingConfig = {
    bankId: "970423",
    bankName: "TPBank",
    accountNo: "15050240504",
    accountName: "Pham Viet Hoang",
    template: "compact2"
};

const momoConfig = {
    phone: "0358682635",
    name: "Phạm Shrek",
    qrImage: "/assets/img/slides/image2.jpg"
};

let currentDiscount = 0;
let basePrice = 0;
let checkInterval;

// ==================== INITIALIZATION ====================
document.addEventListener('DOMContentLoaded', function () {
    // 1. Animation
    document.querySelectorAll('.reveal, .reveal-scale').forEach(el => {
        el.style.opacity = '1';
        el.style.transform = 'none';
        el.classList.add('active');
    });

    // 2. Khởi tạo
    initializePage();
    setupEventListeners();

    // 3. Vẽ QR ngay lập tức (Dùng mã GD từ Server)
    updateQRCode();

    // 4. Tự động lắng nghe tiền về ngay lập tức
    startCheckingPaymentStatus(serverConfig.paymentId);
});

function initializePage() {
    const basePriceElement = document.getElementById('basePrice');
    if (basePriceElement) {
        const priceData = basePriceElement.getAttribute('data-price');
        basePrice = parseFloat(priceData) || 0;
    }
    const bankInfo = document.getElementById('bankInfo');
    if (bankInfo) bankInfo.classList.add('active');
}

function setupEventListeners() {
    const paymentMethods = document.querySelectorAll('input[name="paymentMethod"]');
    paymentMethods.forEach(method => {
        method.addEventListener('change', handlePaymentMethodChange);
    });
}

// ==================== CORE FUNCTIONS ====================

function updateQRCode() {
    // A. Cập nhật Text Mã GD (Dùng mã từ Server)
    document.querySelectorAll('.qr-content').forEach(el => {
        el.textContent = serverConfig.transactionCode;
    });

    // B. Tính tiền (Giá gốc - KM)
    // Lưu ý: Nếu user áp mã giảm giá, QR sẽ cập nhật số tiền mới, nhưng Mã GD vẫn giữ nguyên
    const amount = Math.max(0, basePrice - currentDiscount);

    // C. Phương thức
    const methodEl = document.querySelector('input[name="paymentMethod"]:checked');
    const method = methodEl ? methodEl.value : 'bank';

    // D. Hiển thị
    if (method === 'bank') {
        updateTextContent('displayBankName', bankingConfig.bankName);
        updateTextContent('displayAccountNo', bankingConfig.accountNo);
        updateTextContent('displayAccountName', bankingConfig.accountName);

        // QUAN TRỌNG: Dùng serverConfig.transactionCode để tạo QR
        const qrUrl = `https://img.vietqr.io/image/${bankingConfig.bankId}-${bankingConfig.accountNo}-${bankingConfig.template}.png?amount=${amount}&addInfo=${serverConfig.transactionCode}`;
        const imgBank = document.getElementById('bankQrImage');
        if (imgBank) imgBank.src = qrUrl;
    }
    else if (method === 'momo') {
        updateTextContent('displayMomoPhone', momoConfig.phone);
        updateTextContent('displayMomoName', momoConfig.name);
        const imgMomo = document.getElementById('momoQrImage');
        if (imgMomo) imgMomo.src = momoConfig.qrImage;
    }
}

function updateTextContent(id, value) {
    const el = document.getElementById(id);
    if (el) el.textContent = value;
}

function handlePaymentMethodChange(e) {
    const bankInfo = document.getElementById('bankInfo');
    const momoInfo = document.getElementById('momoInfo');

    bankInfo.classList.remove('active');
    if (momoInfo) momoInfo.classList.remove('active');

    if (e.target.value === 'bank') bankInfo.classList.add('active');
    else if (e.target.value === 'momo') if (momoInfo) momoInfo.classList.add('active');

    updateQRCode();
}

function copyToClipboard(elementId) {
    const text = document.getElementById(elementId).textContent;
    navigator.clipboard.writeText(text).then(() => {
        if (typeof showToast === 'function') showToast('success', 'Đã sao chép', text);
        else alert('Đã sao chép: ' + text);
    });
}

function applyPromo() {
    const promoInput = document.getElementById('promoCode');
    const code = promoInput.value.trim().toUpperCase();
    if (!code) return;

    if (promoCodes[code]) {
        const promo = promoCodes[code];
        if (typeof promo.discount === 'number' && promo.discount < 1) {
            currentDiscount = basePrice * promo.discount;
        } else {
            currentDiscount = promo.discount;
        }
        updatePricing();
        if (typeof showToast === 'function') showToast('success', 'Áp dụng thành công', promo.description);
    } else {
        if (typeof showToast === 'function') showToast('error', 'Lỗi', 'Mã giảm giá không hợp lệ');
    }
}

function updatePricing() {
    const total = basePrice - currentDiscount;
    document.getElementById('basePrice').textContent = formatCurrency(basePrice);
    document.getElementById('totalPrice').textContent = formatCurrency(total);
    updateQRCode();
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount).replace('₫', 'đ');
}

// ==================== MANUAL CHECK (Nút bấm) ====================

async function handlePayment() {
    const btn = document.querySelector('.submit-payment-btn');

    // Khóa nút để tránh bấm liên tục
    btn.disabled = true;
    btn.innerHTML = '<div class="spinner-border spinner-border-sm"></div> Đang kiểm tra...';

    try {
        // Gọi API CheckStatus thủ công
        const response = await fetch(`/Payment/CheckStatus?paymentId=${serverConfig.paymentId}`);
        const data = await response.json();

        if (data.status === 'Completed') {
            // Nếu đã thanh toán xong -> Chuyển trang
            window.location.href = `/Payment/Success?id=${serverConfig.paymentId}`;
        } else {
            showToast('info', 'Chưa nhận được tiền', 'Hệ thống chưa ghi nhận giao dịch. Vui lòng đợi thêm giây lát và thử lại.');

            // Khôi phục nút bấm sau 3 giây
            setTimeout(() => {
                btn.disabled = false;
                btn.innerHTML = '<i class="bi bi-check-circle"></i> Xác Nhận Đã Thanh Toán';
            }, 3000);
        }
    } catch (e) {
        console.error(e);
        // Nếu lỗi mạng cũng hiện Toast luôn
        showToast('error', 'Lỗi kết nối', 'Không thể kiểm tra trạng thái ngay lúc này.');
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-check-circle"></i> Xác Nhận Đã Thanh Toán';
    }
}

// ==================== AUTO CHECK (Chạy ngầm) ====================

function startCheckingPaymentStatus(paymentId) {
    if (!paymentId) return;
    if (checkInterval) clearInterval(checkInterval);

    checkInterval = setInterval(async () => {
        try {
            const response = await fetch(`/Payment/CheckStatus?paymentId=${paymentId}`);
            const data = await response.json();

            if (data.status === 'Completed') {
                clearInterval(checkInterval);
                if (typeof showToast === 'function') showToast('success', 'Thanh toán thành công!', 'Đang chuyển hướng...');

                // Cập nhật giao diện
                updateUiSuccess();

                setTimeout(() => {
                    window.location.href = `/Payment/Success?id=${paymentId}`;
                }, 1500);
            }
        } catch (error) {
            console.error("Auto check error", error);
        }
    }, 3000); // Check mỗi 3 giây
}

function updateUiSuccess() {
    document.querySelectorAll('.qr-code-container').forEach(container => {
        container.innerHTML = `
            <div class="text-center py-4">
                <i class="bi bi-check-circle-fill text-success" style="font-size: 4rem;"></i>
                <h3 class="text-success mt-3">Thanh toán hoàn tất!</h3>
                <p>Cảm ơn bạn đã sử dụng dịch vụ.</p>
            </div>
        `;
    });
}