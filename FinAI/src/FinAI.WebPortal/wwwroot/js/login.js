// ================= TOAST =================
function showToast(type, title, message, duration = 3000) {
    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;

    let icon = '✅';
    if (type === 'error') icon = '❌';
    if (type === 'info') icon = 'ℹ️';

    toast.innerHTML = `
        <div class="toast-icon">${icon}</div>
        <div class="toast-content">
            <div class="toast-title">${title}</div>
            <div class="toast-message">${message}</div>
        </div>
        <button class="toast-close">×</button>
    `;

    container.appendChild(toast);

    toast.querySelector('.toast-close').onclick = () => {
        toast.classList.add('hiding');
        setTimeout(() => toast.remove(), 300);
    };

    setTimeout(() => {
        toast.classList.add('hiding');
        setTimeout(() => toast.remove(), 300);
    }, duration);
}

// ================= THEME =================
function toggleTheme() {
    const body = document.body;
    const icon = document.querySelector('#themeToggle .theme-icon');
    const logo = document.getElementById('logoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        icon.textContent = '☀️';
        logo.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
    } else {
        icon.textContent = '🌙';
        logo.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
    }
}

document.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        document.querySelector('#themeToggle .theme-icon').textContent = '☀️';
        document.getElementById('logoImg').src = '/assets/img/logo_chuden.png';
    }
});

// ================= PASSWORD =================
function togglePassword() {
    const input = document.getElementById('password');
    const icon = document.getElementById('toggleIcon');

    if (!input || !icon) return;

    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.replace('bi-eye', 'bi-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.replace('bi-eye-slash', 'bi-eye');
    }
}

// ================= LOGIN =================
document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('loginForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        const btn = document.getElementById('loginBtn');
        const btnText = btn.querySelector('.btn-text');

        const emailInput = form.querySelector('input[name="Email"]');
        const passwordInput = form.querySelector('input[name="Password"]');

        if (!emailInput || !passwordInput) {
            showToast('error', 'Lỗi giao diện', 'Không tìm thấy input');
            return;
        }

        const email = emailInput.value.trim();
        const password = passwordInput.value.trim();

        if (!email || !password) {
            showToast(
                'error',
                'Thiếu thông tin',
                'Vui lòng nhập email và mật khẩu',
                4000
            );
            return;
        }

        btn.disabled = true;
        btnText.textContent = 'Đang đăng nhập...';

        const formData = new FormData(form);

        try {
            const response = await fetch('/Authentication/Login', {
                method: 'POST',
                body: formData
            });

            if (!response.ok) {
                throw new Error('HTTP Error');
            }

            const result = await response.json();

            if (result.success) {
                showToast(
                    'success',
                    'Đăng nhập thành công',
                    'Đang chuyển hướng...',
                    1500
                );
                setTimeout(() => {
                    window.location.href = result.redirectUrl || '/';
                }, 1500);
            } else {
                showToast(
                    'error',
                    'Đăng nhập thất bại',
                    result.message || 'Sai email hoặc mật khẩu',
                    4000
                );
                btn.disabled = false;
                btnText.textContent = 'Đăng Nhập';
            }
        } catch (err) {
            console.error(err);
            showToast(
                'error',
                'Lỗi hệ thống',
                'Không thể kết nối máy chủ',
                4000
            );
            btn.disabled = false;
            btnText.textContent = 'Đăng Nhập';
        }
    });
});

// ================= OTHER =================
function loginWithGoogle() {
    showToast('info', 'Đang phát triển', 'Google Login chưa sẵn sàng', 3000);
}

function loginWithFacebook() {
    showToast('info', 'Đang phát triển', 'Facebook Login chưa sẵn sàng', 3000);
}

function forgotPassword(e) {
    e.preventDefault();
    showToast('info', 'Quên mật khẩu', 'Tính năng đang được phát triển', 3000);
}
