// Tab Switching
function switchTab(tabName, clickedBtn) {
    const tabs = document.querySelectorAll('.tab-content');
    tabs.forEach(tab => tab.classList.remove('active'));

    const targetTab = document.getElementById(tabName);
    if (targetTab) {
        targetTab.classList.add('active');
    }

    const navLinks = document.querySelectorAll('#profileTabs .nav-link');
    navLinks.forEach(btn => btn.classList.remove('active'));

    if (clickedBtn) {
        clickedBtn.classList.add('active');
    }
}

// Theme Toggle (unchanged)
function toggleTheme() {
    const body = document.body;
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle ? themeToggle.querySelector('.theme-icon') : null;
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        if (themeIcon) themeIcon.textContent = '☀️';
        if (logoImg) logoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach(shape => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        if (themeIcon) themeIcon.textContent = '🌙';
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach(shape => {
            shape.style.filter = 'brightness(1)';
        });
    }
}

// Upload Avatar - NEW implementation: POST to server and update UI
async function uploadAvatar(event) {
    const file = event.target.files && event.target.files[0];
    if (!file) return;

    const allowed = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];
    if (!allowed.includes(file.type)) {
        alert('Vui lòng chọn ảnh (jpg, png, gif, webp).');
        return;
    }

    const maxBytes = 5 * 1024 * 1024; // 5MB
    if (file.size > maxBytes) {
        alert('Kích thước ảnh không được vượt quá 5MB.');
        return;
    }

    // Preview locally immediately
    const reader = new FileReader();
    reader.onload = function (e) {
        const avatarImg = document.getElementById('profileImage');
        const avatarPlaceholder = document.getElementById('avatarPlaceholder');

        if (avatarImg) {
            avatarImg.src = e.target.result;
            avatarImg.style.display = 'block';
        }
        if (avatarPlaceholder) {
            avatarPlaceholder.style.display = 'none';
        }
    };
    reader.readAsDataURL(file);

    // Send to server
    try {
        const formData = new FormData();
        formData.append('avatar', file);

        const resp = await fetch('/Profile/UploadAvatar', {
            method: 'POST',
            body: formData,
            credentials: 'same-origin'
        });

        const json = await resp.json();

        if (!resp.ok || !json.success) {
            console.error('Upload failed', json);
            alert('Không thể upload ảnh. Vui lòng thử lại.');
            return;
        }

        // Update UI with returned URL (use absolute or relative path)
        const url = json.url;
        const avatarImg = document.getElementById('profileImage');
        const avatarPlaceholder = document.getElementById('avatarPlaceholder');

        if (avatarImg) {
            avatarImg.src = url;
            avatarImg.style.display = 'block';
        }
        if (avatarPlaceholder) {
            avatarPlaceholder.style.display = 'none';
        }

        // Update header avatars if present
        const navAvatar = document.getElementById('avatarImg');
        const navPlaceholder = document.getElementById('avatarPlaceholderNav');
        if (navAvatar) {
            navAvatar.src = url;
            navAvatar.style.display = 'block';
        }
        if (navPlaceholder) {
            navPlaceholder.style.display = 'none';
        }

        // Optionally show success feedback
        alert('Ảnh đại diện đã được cập nhật.');
    } catch (err) {
        console.error('Upload error', err);
        alert('Có lỗi khi upload ảnh.');
    }
}

// Delete Account
function deleteAccount() {
    const confirmation = confirm(
        '⚠️ CẢNH BÁO: Bạn có chắc chắn muốn xóa tài khoản?\n\n' +
        'Hành động này sẽ:\n' +
        '• Xóa vĩnh viễn tất cả dữ liệu của bạn\n' +
        '• Hủy tất cả lịch hẹn đang có\n' +
        '• Không thể khôi phục\n\n' +
        'Nhấn OK để tiếp tục hoặc Cancel để hủy.'
    );

    if (confirmation) {
        const doubleCheck = prompt('Nhập "XÓA TÀI KHOẢN" để xác nhận:');
        if (doubleCheck === 'XÓA TÀI KHOẢN') {
            localStorage.clear();
            alert('✅ Tài khoản đã được xóa. Bạn sẽ được chuyển về trang chủ.');
            window.location.href = 'Home.html';
        } else {
            alert('❌ Xác nhận không đúng. Hủy xóa tài khoản.');
        }
    }
}

// Mobile Menu Toggle
function toggleMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    navLinks.classList.toggle('active');
    menuToggle.classList.toggle('active');
}

function closeMobileMenu() {
    document.getElementById('navLinks').classList.remove('active');
    document.getElementById('mobileMenuToggle').classList.remove('active');
}

// Navigation Functions
function handleLogin() {
    window.location.href = 'login.html';
}

// Renamed to avoid clobbering the header logout handler that submits the server logout form.
function localHandleLogout() {
    if (confirm('Bạn có chắc chắn muốn đăng xuất?')) {
        localStorage.removeItem('userData');
        window.location.href = 'Home.html';
    }
}

function goToProfile() {
    // Already on profile page
}

function goToSettings() {
    switchTab('settings');
    const settingsBtn = document.querySelectorAll('.nav-link')[2];
    const allBtns = document.querySelectorAll('.nav-link');
    allBtns.forEach(btn => btn.classList.remove('active'));
    settingsBtn.classList.add('active');
}

function goToHistory() {
    switchTab('history');
    const historyBtn = document.querySelectorAll('.nav-link')[1];
    const allBtns = document.querySelectorAll('.nav-link');
    allBtns.forEach(btn => btn.classList.remove('active'));
    historyBtn.classList.add('active');
}

function goToAppointments() {
    alert('📅 Chức năng đang được phát triển!');
}

// Smooth scroll
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// Notification settings
document.querySelectorAll('.form-check-input').forEach(checkbox => {
    checkbox.addEventListener('change', function () {
        const setting = this.id;
        const isChecked = this.checked;
        console.log(`Setting ${setting} changed to: ${isChecked}`);
    });
});

