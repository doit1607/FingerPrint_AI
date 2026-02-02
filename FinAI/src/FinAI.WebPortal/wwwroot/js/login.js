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

// ========== THEME ==========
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
document.addEventListener('DOMContentLoaded', () => {
    const forgotForm = document.getElementById('forgotPasswordForm');

    if (forgotForm) {
        forgotForm.addEventListener('submit', async function (e) {
            e.preventDefault(); // CHẶN KHÔNG CHO TRÌNH DUYỆT LOAD LẠI TRANG

            const btn = this.querySelector('.login-btn');
            const btnText = btn.querySelector('.btn-text');
            const formData = new FormData(this);

            // Hiệu ứng nút bấm
            btn.disabled = true;
            const originalText = btnText.textContent;
            btnText.textContent = 'Đang xử lý...';

            try {
                const response = await fetch(this.action, {
                    method: 'POST',
                    body: formData,
                    headers: {
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                    }
                });

                const result = await response.json();

                if (result.success) {
                    // HIỆN THÔNG BÁO THÀNH CÔNG
                    showToast('success', 'Thành công!', result.message, 8000);
                    this.reset(); // Xóa trắng email đã nhập
                } else {
                    showToast('error', 'Lỗi', result.message, 5000);
                }
            } catch (err) {
                showToast('error', 'Lỗi hệ thống', 'Không thể kết nối máy chủ', 4000);
            } finally {
                btn.disabled = false;
                btnText.textContent = originalText;
            }
        });
    }
});
// ========== PASSWORD ==========
function togglePassword() {
    const input = document.getElementById('password');
    const icon = document.getElementById('toggleIcon');

    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.replace('bi-eye', 'bi-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.replace('bi-eye-slash', 'bi-eye');
    }
}

// ========== LOGIN HANDLE ==========
document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('loginForm');
    if (!form) return;

    form.addEventListener('submit', async function (e) {
        e.preventDefault();

        const btn = document.getElementById('loginBtn');
        const btnText = btn.querySelector('.btn-text');
        const formData = new FormData(this);

        // ... (Phần validate username/pass giữ nguyên) ...

        btn.disabled = true;
        btnText.textContent = 'Đang đăng nhập...';
        showToast('info', 'Đang xử lý', 'Vui lòng chờ...', 2000);

        try {
            // Sửa: Thêm headers Accept JSON để đảm bảo server trả về JSON đúng
            const response = await fetch('/Authentication/Login', {
                method: 'POST',
                body: formData, // Nếu Backend nhận [FromForm] thì để nguyên, nếu [FromBody] thì phải stringify
                credentials: 'same-origin'
            });

            const result = await response.json();

            await new Promise(r => setTimeout(r, 1200));

            if (result.success) {
                // ============================================================
                // QUAN TRỌNG: LƯU TOKEN VÀO LOCAL STORAGE
                // ============================================================
                if (result.accessToken) {
                    localStorage.setItem('accessToken', result.accessToken);
                }

                if (result.refreshToken) {
                    localStorage.setItem('refreshToken', result.refreshToken);
                }

                // Lưu tạm thông tin user để hiển thị ngay trên Header (tránh đợi gọi API CheckAuth)
                if (result.user) {
                    const userData = {
                        name: result.user.lastName || result.user.firstName, // Hoặc gộp cả 2
                        email: result.user.email,
                        avatarUrl: result.user.avatarUrl,
                        role: result.user.role
                    };
                    localStorage.setItem('userData', JSON.stringify(userData));
                }
                // ============================================================

                showToast('success', 'Đăng nhập thành công', 'Đang chuyển hướng...', 1500);
                setTimeout(() => {
                    window.location.href = result.redirectUrl || '/';
                }, 1500);
            } else {
                showToast('error', 'Đăng nhập thất bại', result.message || 'Sai tài khoản hoặc mật khẩu', 4000);
                btn.disabled = false;
                btnText.textContent = 'Đăng Nhập';
            }
        } catch (err) {
            console.error(err);
            showToast('error', 'Lỗi hệ thống', 'Không thể kết nối máy chủ', 4000);
            btn.disabled = false;
            btnText.textContent = 'Đăng Nhập';
        }
    });
});

// ========== OTHER ==========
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