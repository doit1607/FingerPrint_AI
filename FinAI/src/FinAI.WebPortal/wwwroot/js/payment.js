// ==================== PAYMENT PAGE JAVASCRIPT ====================

// Promo codes database
const promoCodes = {
    'HIFIVE10': { discount: 0.10, description: 'Giảm 10%' },
    'FIRST50': { discount: 50000, description: 'Giảm 50.000đ cho khách hàng mới' },
    'STUDENT20': { discount: 0.20, description: 'Giảm 20% cho học sinh sinh viên' }
};

let currentDiscount = 0;
let basePrice = 500000;

// Initialize on page load
document.addEventListener('DOMContentLoaded', function () {
    // Force remove all animations immediately
    document.querySelectorAll('.reveal, .reveal-scale').forEach(el => {
        el.style.opacity = '1';
        el.style.transform = 'none';
        el.style.transition = 'none';
        el.classList.add('active');
    });

    // Force cards to be visible and aligned
    document.querySelectorAll('.order-summary-card, .payment-form-card').forEach(el => {
        el.style.opacity = '1';
        el.style.transform = 'none';
    });

    initializePage();
    setupEventListeners();
    setMinDate();
});

function initializePage() {
    // Load service from URL params if exists
    const urlParams = new URLSearchParams(window.location.search);
    const serviceId = urlParams.get('service');

    if (serviceId) {
        loadServiceData(serviceId);
    }

    // Show bank info by default
    document.getElementById('bankInfo').classList.add('active');

    // Calculate initial price
    updatePricing();
}

function setupEventListeners() {
    // Payment method change
    const paymentMethods = document.querySelectorAll('input[name="paymentMethod"]');
    paymentMethods.forEach(method => {
        method.addEventListener('change', handlePaymentMethodChange);
    });

    // Form validation on submit
    const form = document.querySelector('.payment-form');
    if (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            handlePayment();
        });
    }
}

function setMinDate() {
    // Set minimum date to tomorrow
    const today = new Date();
    today.setDate(today.getDate() + 1);
    const minDate = today.toISOString().split('T')[0];
    document.getElementById('appointmentDate').setAttribute('min', minDate);
}

function loadServiceData(serviceId) {
    // In real implementation, this would fetch from server
    const services = {
        'basic': {
            name: 'Gói Phân Tích Cơ Bản',
            description: 'Phân tích 10 dấu vân tay cơ bản',
            price: 500000,
        },
        'standard': {
            name: 'Gói Phân Tích Tiêu Chuẩn',
            description: 'Phân tích chi tiết và tư vấn',
            price: 800000,
        },
        'premium': {
            name: 'Gói Phân Tích Nâng Cao',
            description: 'Phân tích chuyên sâu với báo cáo đầy đủ',
            price: 1200000,
        }
    };

    const service = services[serviceId];
    if (service) {
        basePrice = service.price;
        updateServiceDisplay(service);
        updatePricing();
    }
}

function updateServiceDisplay(service) {
    const serviceInfo = document.querySelector('.service-info');
    if (serviceInfo) {
        serviceInfo.querySelector('.service-icon-small').textContent = service.icon;
        serviceInfo.querySelector('h3').textContent = service.name;
        serviceInfo.querySelector('p').textContent = service.description;
    }
}

function handlePaymentMethodChange(e) {
    const bankInfo = document.getElementById('bankInfo');
    const momoInfo = document.getElementById('momoInfo');

    // Hide all payment info
    bankInfo.classList.remove('active');
    if (momoInfo) momoInfo.classList.remove('active');

    // Show selected payment info
    if (e.target.value === 'bank') {
        bankInfo.classList.add('active');
    } else if (e.target.value === 'momo') {
        if (momoInfo) momoInfo.classList.add('active');
    }
    // Cash payment doesn't need additional info
}

function applyPromo() {
    const promoInput = document.getElementById('promoCode');
    const promoMessage = document.getElementById('promoMessage');
    const code = promoInput.value.trim().toUpperCase();

    if (!code) {
        showPromoMessage('Vui lòng nhập mã giảm giá', 'error');
        return;
    }

    if (promoCodes[code]) {
        const promo = promoCodes[code];

        // Calculate discount
        if (typeof promo.discount === 'number' && promo.discount < 1) {
            // Percentage discount
            currentDiscount = basePrice * promo.discount;
        } else {
            // Fixed amount discount
            currentDiscount = promo.discount;
        }

        updatePricing();
        showPromoMessage(`✓ Áp dụng thành công: ${promo.description}`, 'success');
        promoInput.value = '';

        // Add animation
        const discountRow = document.querySelector('.discount-row');
        discountRow.style.animation = 'pulse 0.5s ease';
        setTimeout(() => {
            discountRow.style.animation = '';
        }, 500);
    } else {
        showPromoMessage('Mã giảm giá không hợp lệ', 'error');
    }
}

function showPromoMessage(message, type) {
    const promoMessage = document.getElementById('promoMessage');
    promoMessage.textContent = message;
    promoMessage.className = `promo-message ${type}`;
}

function updatePricing() {
    const processingFee = 0; // Can add processing fee logic here
    const total = basePrice + processingFee - currentDiscount;

    // Update display
    document.getElementById('basePrice').textContent = formatCurrency(basePrice);
    document.getElementById('processingFee').textContent = formatCurrency(processingFee);
    document.getElementById('discount').textContent = currentDiscount > 0 ? '-' + formatCurrency(currentDiscount) : '0đ';
    document.getElementById('totalPrice').textContent = formatCurrency(total);

    // Update price display
    const priceValue = document.querySelector('.price-value');
    if (priceValue) {
        priceValue.textContent = (total / 1000).toFixed(0) + '.000';
    }
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount).replace('₫', 'đ');
}

function validateForm() {
    const fullName = document.getElementById('fullName').value.trim();
    const phone = document.getElementById('phone').value.trim();
    const email = document.getElementById('email').value.trim();
    const appointmentDate = document.getElementById('appointmentDate').value;
    const appointmentTime = document.getElementById('appointmentTime').value;
    const agreeTerms = document.getElementById('agreeTerms').checked;

    if (!fullName) {
        showNotification('Vui lòng nhập họ tên', 'error');
        return false;
    }

    if (!phone || !isValidPhone(phone)) {
        showNotification('Số điện thoại không hợp lệ', 'error');
        return false;
    }

    if (!email || !isValidEmail(email)) {
        showNotification('Email không hợp lệ', 'error');
        return false;
    }

    if (!appointmentDate) {
        showNotification('Vui lòng chọn ngày hẹn', 'error');
        return false;
    }

    if (!appointmentTime) {
        showNotification('Vui lòng chọn giờ hẹn', 'error');
        return false;
    }

    if (!agreeTerms) {
        showNotification('Vui lòng đồng ý với điều khoản dịch vụ', 'error');
        return false;
    }

    return true;
}

function isValidPhone(phone) {
    const phoneRegex = /(84|0[3|5|7|8|9])+([0-9]{8})\b/;
    return phoneRegex.test(phone);
}

function isValidEmail(email) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

function handlePayment() {
    if (!validateForm()) {
        return;
    }

    // Get form data
    const formData = {
        fullName: document.getElementById('fullName').value.trim(),
        phone: document.getElementById('phone').value.trim(),
        email: document.getElementById('email').value.trim(),
        appointmentDate: document.getElementById('appointmentDate').value,
        appointmentTime: document.getElementById('appointmentTime').value,
        paymentMethod: document.querySelector('input[name="paymentMethod"]:checked').value,
        notes: document.getElementById('notes').value.trim(),
        totalAmount: basePrice - currentDiscount,
        discount: currentDiscount
    };

    // Show loading
    const submitBtn = document.querySelector('.submit-payment-btn');
    const originalText = submitBtn.innerHTML;
    submitBtn.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
    submitBtn.disabled = true;

    // Simulate API call
    setTimeout(() => {
        // In real implementation, send to server
        console.log('Payment data:', formData);

        // Show success
        showSuccessModal(formData);

        // Reset button
        submitBtn.innerHTML = originalText;
        submitBtn.disabled = false;
    }, 2000);
}

function showSuccessModal(formData) {
    const modal = document.createElement('div');
    modal.className = 'payment-success-modal';
    modal.innerHTML = `
        <div class="modal-overlay" onclick="closeSuccessModal()"></div>
        <div class="modal-content">
            <div class="success-icon">
                <i class="bi bi-check-circle-fill"></i>
            </div>
            <h2>Đặt Dịch Vụ Thành Công!</h2>
            <p>Cảm ơn bạn đã tin tưởng Hi!Five</p>
            
            <div class="booking-details">
                <div class="detail-item">
                    <span class="detail-label">Họ tên:</span>
                    <span class="detail-value">${formData.fullName}</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Số điện thoại:</span>
                    <span class="detail-value">${formData.phone}</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Email:</span>
                    <span class="detail-value">${formData.email}</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Ngày hẹn:</span>
                    <span class="detail-value">${formatDate(formData.appointmentDate)} - ${formData.appointmentTime}</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Tổng tiền:</span>
                    <span class="detail-value highlight">${formatCurrency(formData.totalAmount)}</span>
                </div>
            </div>
            
            <div class="modal-info">
                <i class="bi bi-info-circle"></i>
                <p>Chúng tôi đã gửi email xác nhận đến <strong>${formData.email}</strong></p>
            </div>
            
            <div class="modal-actions">
                <button class="btn-secondary" onclick="closeSuccessModal()">Đóng</button>
                <button class="btn-primary" onclick="window.location.href='/'">Về Trang Chủ</button>
            </div>
        </div>
    `;

    document.body.appendChild(modal);

    // Add styles
    const style = document.createElement('style');
    style.textContent = `
        .payment-success-modal {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            z-index: 10000;
            display: flex;
            align-items: center;
            justify-content: center;
            animation: fadeIn 0.3s ease;
        }
        
        .modal-overlay {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.8);
            backdrop-filter: blur(10px);
        }
        
        .modal-content {
            position: relative;
            background: rgba(22, 33, 62, 0.95);
            border: 1px solid rgba(167, 139, 250, 0.3);
            border-radius: 30px;
            padding: 3rem;
            max-width: 600px;
            width: 90%;
            text-align: center;
            animation: slideUp 0.5s ease;
        }
        
        .success-icon {
            font-size: 5rem;
            color: #10b981;
            margin-bottom: 1.5rem;
            animation: scaleIn 0.5s ease;
        }
        
        .modal-content h2 {
            color: white;
            font-size: 2rem;
            margin-bottom: 0.5rem;
        }
        
        .modal-content > p {
            color: rgba(255, 255, 255, 0.7);
            font-size: 1.1rem;
            margin-bottom: 2rem;
        }
        
        .booking-details {
            background: rgba(167, 139, 250, 0.1);
            border-radius: 20px;
            padding: 2rem;
            margin-bottom: 2rem;
            text-align: left;
        }
        
        .detail-item {
            display: flex;
            justify-content: space-between;
            padding: 1rem 0;
            border-bottom: 1px solid rgba(167, 139, 250, 0.1);
        }
        
        .detail-item:last-child {
            border-bottom: none;
        }
        
        .detail-label {
            color: rgba(255, 255, 255, 0.6);
        }
        
        .detail-value {
            color: white;
            font-weight: 600;
        }
        
        .detail-value.highlight {
            background: linear-gradient(135deg, #a78bfa, #ec4899);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            font-size: 1.3rem;
        }
        
        .modal-info {
            background: rgba(59, 130, 246, 0.1);
            border: 1px solid rgba(59, 130, 246, 0.3);
            border-radius: 15px;
            padding: 1rem;
            margin-bottom: 2rem;
            display: flex;
            align-items: center;
            gap: 1rem;
        }
        
        .modal-info i {
            color: #3b82f6;
            font-size: 1.5rem;
        }
        
        .modal-info p {
            color: rgba(255, 255, 255, 0.8);
            font-size: 0.95rem;
            margin: 0;
        }
        
        .modal-actions {
            display: flex;
            gap: 1rem;
        }
        
        .btn-secondary,
        .btn-primary {
            flex: 1;
            padding: 1rem;
            border: none;
            border-radius: 50px;
            font-size: 1rem;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
        }
        
        .btn-secondary {
            background: rgba(167, 139, 250, 0.2);
            color: white;
            border: 1px solid rgba(167, 139, 250, 0.3);
        }
        
        .btn-secondary:hover {
            background: rgba(167, 139, 250, 0.3);
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #a78bfa, #ec4899);
            color: white;
        }
        
        .btn-primary:hover {
            transform: translateY(-3px);
            box-shadow: 0 10px 30px rgba(167, 139, 250, 0.4);
        }
        
        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }
        
        @keyframes slideUp {
            from {
                opacity: 0;
                transform: translateY(50px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        
        @keyframes scaleIn {
            from {
                transform: scale(0);
            }
            to {
                transform: scale(1);
            }
        }
        
        @keyframes pulse {
            0%, 100% { transform: scale(1); }
            50% { transform: scale(1.05); }
        }
        
        body.light-theme .modal-content {
            background: rgba(255, 255, 255, 0.98);
        }
        
        body.light-theme .modal-content h2 {
            color: #1a1a2e;
        }
        
        body.light-theme .modal-content > p {
            color: #4a5568;
        }
        
        body.light-theme .detail-label {
            color: #718096;
        }
        
        body.light-theme .detail-value {
            color: #1a1a2e;
        }
        
        body.light-theme .modal-info p {
            color: #4a5568;
        }
    `;
    document.head.appendChild(style);
}

function closeSuccessModal() {
    const modal = document.querySelector('.payment-success-modal');
    if (modal) {
        modal.style.animation = 'fadeOut 0.3s ease';
        setTimeout(() => {
            modal.remove();
        }, 300);
    }
}

function formatDate(dateString) {
    const date = new Date(dateString);
    const options = { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' };
    return date.toLocaleDateString('vi-VN', options);
}

function showNotification(message, type) {
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.innerHTML = `
        <i class="bi bi-${type === 'error' ? 'x-circle' : 'check-circle'}"></i>
        <span>${message}</span>
    `;

    document.body.appendChild(notification);

    // Add styles if not exist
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

// Add CSS animation for fadeOut
const styleSheet = document.createElement('style');
styleSheet.textContent = `
    @keyframes fadeOut {
        to {
            opacity: 0;
        }
    }
`;
document.head.appendChild(styleSheet);