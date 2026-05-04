// Toast Notification Function
function showToast(type, title, message, duration = 3000) {
    const toastContainer = document.getElementById('toastContainer');

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;

    let icon = '✅';
    if (type === 'error') icon = '❌';
    else if (type === 'info') icon = 'ℹ️';
    else if (type === 'warning') icon = '⚠️';

    toast.innerHTML = `
                <div class="toast-icon">${icon}</div>
                <div class="toast-content">
                    <div class="toast-title">${title}</div>
                    <div class="toast-message">${message}</div>
                </div>
                <button class="toast-close" onclick="closeToast(this)">×</button>
            `;

    toastContainer.appendChild(toast);

    setTimeout(() => {
        closeToast(toast.querySelector('.toast-close'));
    }, duration);
}

function closeToast(button) {
    const toast = button.closest('.toast');
    if (toast) {
        toast.classList.add('hiding');
        setTimeout(() => {
            toast.remove();
        }, 300);
    }
}

// Theme Toggle
function toggleTheme() {
    const body = document.body;
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        themeIcon.textContent = '🌙';
        logoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1)';
        });
    }
}

// Load saved theme
window.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        logoImg.src = '/assets/img/logo_chutrang.png';
    }
});

// Toggle Password Visibility
function togglePassword(inputId, iconId) {
    const passwordInput = document.getElementById(inputId);
    const toggleIcon = document.getElementById(iconId);

    if (passwordInput.type === 'password') {
        passwordInput.type = 'text';
        toggleIcon.classList.remove('bi-eye');
        toggleIcon.classList.add('bi-eye-slash');
    } else {
        passwordInput.type = 'password';
        toggleIcon.classList.remove('bi-eye-slash');
        toggleIcon.classList.add('bi-eye');
    }
}

// Handle Register with AJAX
document.getElementById('registerForm').addEventListener('submit', async function (event) {
    event.preventDefault();

    const registerBtn = document.getElementById('registerBtn');
    const btnText = registerBtn.querySelector('.btn-text');
    const formData = new FormData(this);

    // Client-side validation
    const password = document.getElementById('password').value;
    const confirmPassword = document.getElementById('confirmPassword').value;
    const terms = document.getElementById('terms').checked;

    if (password !== confirmPassword) {
        showToast('error', 'Lỗi xác thực', 'Mật khẩu xác nhận không khớp!', 4000);
        return;
    }

    if (!terms) {
        showToast('error', 'Lỗi xác thực', 'Vui lòng đồng ý với điều khoản dịch vụ!', 4000);
        return;
    }

    // Add loading state
    registerBtn.classList.add('loading');
    registerBtn.disabled = true;
    btnText.textContent = 'Đang đăng ký...';

    // Show loading toast
    showToast('info', 'Đang xử lý', 'Vui lòng đợi...', 2000);

    try {
        const response = await fetch('/Authentication/Register', {
            method: 'POST',
            body: formData
        });

        const result = await response.json();

        // Simulate 2 second delay
        await new Promise(resolve => setTimeout(resolve, 2000));

        if (result.success) {
            // Show success toast
            showToast('success', 'Đăng ký thành công!', 'Đang chuyển hướng...', 1500);

            // Wait a bit then redirect
            setTimeout(() => {
                window.location.href = result.redirectUrl || '/';
            }, 1500);
        } else {
            // Show error toast
            showToast('error', 'Đăng ký thất bại', result.message, 4000);

            // Reset button
            registerBtn.classList.remove('loading');
            registerBtn.disabled = false;
            btnText.textContent = 'Đăng Ký';
        }
    } catch (error) {
        console.error('Register error:', error);
        showToast('error', 'Lỗi hệ thống', 'Đã xảy ra lỗi. Vui lòng thử lại!', 4000);

        // Reset button
        registerBtn.classList.remove('loading');
        registerBtn.disabled = false;
        btnText.textContent = 'Đăng Ký';
    }
});

// Social Register Functions
function registerWithGoogle() {
    showToast('info', 'Tính năng đang phát triển', 'Tích hợp với Google OAuth đang được hoàn thiện', 3000);
}

function registerWithFacebook() {
    showToast('info', 'Tính năng đang phát triển', 'Tích hợp với Facebook Login đang được hoàn thiện', 3000);
}

// Show Terms
function showTerms(event) {
    event.preventDefault();
    showToast('info', 'Điều khoản dịch vụ', 'Nội dung điều khoản dịch vụ sẽ được hiển thị ở đây...', 5000);
}

function showPrivacy(event) {
    event.preventDefault();
    showToast('info', 'Chính sách bảo mật', 'Nội dung chính sách bảo mật sẽ được hiển thị ở đây...', 5000);
}