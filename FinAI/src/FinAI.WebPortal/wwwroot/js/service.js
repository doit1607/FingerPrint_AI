// ===== SERVICES DATA =====
const services = [
    {
        icon: '👤',
        title: 'Gói Cá Nhân Cơ Bản',
        description: 'Phân tích sinh trắc học vân tay toàn diện cho cá nhân, phù hợp với người muốn tìm hiểu bản thân',
        features: [
            'Quét và phân tích 10 ngón tay',
            'Báo cáo chi tiết 30+ trang',
            'Phân tích tính cách và năng lực',
            'Tư vấn trực tiếp 1 giờ',
            'Hỗ trợ sau phân tích 1 tháng'
        ],
        price: '2.500.000',
        unit: 'VNĐ',
        popular: false
    },
    {
        icon: '⭐',
        title: 'Gói Định Hướng Nghề Nghiệp',
        description: 'Dành cho học sinh, sinh viên và người muốn chuyển đổi nghề nghiệp',
        features: [
            'Tất cả dịch vụ gói cơ bản',
            'Báo cáo định hướng nghề nghiệp chi tiết',
            'Phân tích 8 loại trí thông minh',
            'Tư vấn lộ trình phát triển sự nghiệp',
            'Hỗ trợ sau phân tích 3 tháng'
        ],
        price: '4.200.000',
        unit: 'VNĐ',
        popular: true
    },
    {
        icon: '👨‍👩‍👧‍👦',
        title: 'Gói Gia Đình',
        description: 'Phân tích cho cả gia đình, giúp hiểu rõ và hỗ trợ nhau tốt hơn',
        features: [
            'Phân tích cho 2-4 thành viên',
            'Báo cáo từng người + báo cáo tổng hợp',
            'Tư vấn phương pháp giáo dục con',
            'Phân tích tương thích trong gia đình',
            'Hỗ trợ sau phân tích 6 tháng'
        ],
        price: '7.500.000',
        unit: 'VNĐ',
        popular: false
    }
];

// ===== RENDER SERVICES =====
function renderServices() {
    const servicesGrid = document.getElementById('servicesGrid');
    servicesGrid.innerHTML = services.map(service => `
    <div class="service-card">
        ${service.popular ? '<span class="popular-badge">🔥 PHỔ BIẾN NHẤT</span>' : ''}
        <div class="service-header">
            <div class="service-icon">${service.icon}</div>
            <h2 class="service-title">${service.title}</h2>
            <p class="service-description">${service.description}</p>
        </div>
        <div class="service-body">
            <ul class="service-features">
                ${service.features.map(feature => `<li>${feature}</li>`).join('')}
            </ul>
            <div class="service-price">
                <div class="price-label">Chỉ từ</div>
                <div class="price-amount">${service.price}</div>
                <div class="price-unit">${service.unit}</div>
            </div>
            <button class="service-button" onclick="bookService('${service.title}')">
                Đăng Ký Ngay
            </button>
        </div>
    </div>
    `).join('');

    // Trigger animations
    setTimeout(() => {
        animateServiceCards();
    }, 100);
}

// Initial render
renderServices();

// ===== ANIMATE SERVICE CARDS =====
function animateServiceCards() {
    const serviceCards = document.querySelectorAll('.service-card');
    serviceCards.forEach((card, index) => {
        setTimeout(() => {
            card.classList.add('animate');
        }, index * 150);
    });
}

// ===== BOOK SERVICE =====
function bookService(serviceName) {
    alert(`Bạn đã chọn "${serviceName}".\nChúng tôi sẽ liên hệ với bạn trong thời gian sớm nhất!\n\n📞 Hotline: 0123-456-789\n📧 Email: contact@hifive.com`);
}

// ===== HEADER SCROLL EFFECT =====
window.addEventListener('scroll', () => {
    const header = document.getElementById('header');
    if (window.scrollY > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
    }
});

// ===== INTERSECTION OBSERVER FOR ANIMATIONS =====
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -100px 0px'
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('active');
            observer.unobserve(entry.target);
        }
    });
}, observerOptions);

// Observe reveal elements
setTimeout(() => {
    document.querySelectorAll('.reveal, .reveal-scale').forEach(el => {
        observer.observe(el);
    });
}, 100);

// ===== THEME TOGGLE =====
function toggleTheme() {
    const body = document.body;
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');
    const footerLogoImg = document.getElementById('footerLogoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        footerLogoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        themeIcon.textContent = '🌙';
        logoImg.src = '/assets/img/logo_chutrang.png';
        footerLogoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1)';
        });
    }
}

// ===== LOAD SAVED THEME =====
window.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');
    const footerLogoImg = document.getElementById('footerLogoImg');

    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        footerLogoImg.src = '/assets/img/logo_chuden.png';
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        logoImg.src = '/assets/img/logo_chutrang.png';
        footerLogoImg.src = '/assets/img/logo_chutrang.png';
    }

    // Check if user is logged in
    const userData = localStorage.getItem('userData');
    if (userData) {
        const user = JSON.parse(userData);
        simulateLogin(user.name, user.role, user.avatarUrl);
    }
});

// ===== MOBILE MENU =====
function toggleMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    navLinks.classList.toggle('active');
    menuToggle.classList.toggle('active');
}

function closeMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    navLinks.classList.remove('active');
    menuToggle.classList.remove('active');
}

document.addEventListener('click', function (event) {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    const nav = document.querySelector('nav');

    if (!nav.contains(event.target) && navLinks.classList.contains('active')) {
        closeMobileMenu();
    }
});

// ===== LOGIN/LOGOUT =====
function handleLogin() {
    window.location.href = '/login.html';
}

function handleLogout() {
    if (confirm('Bạn có chắc chắn muốn đăng xuất?')) {
        document.getElementById('loginBtn').style.display = 'block';
        document.getElementById('userProfile').style.display = 'none';
        localStorage.removeItem('userData');
        alert('Đã đăng xuất thành công!');
    }
}

function simulateLogin(name, role, avatarUrl = '') {
    document.getElementById('loginBtn').style.display = 'none';
    document.getElementById('userProfile').style.display = 'flex';
    document.getElementById('userName').textContent = name;
    document.getElementById('userRole').textContent = role;

    if (avatarUrl) {
        document.getElementById('avatarImg').src = avatarUrl;
        document.getElementById('avatarImg').style.display = 'block';
        document.getElementById('avatarPlaceholder').style.display = 'none';
    } else {
        document.getElementById('avatarPlaceholder').textContent = name.charAt(0).toUpperCase();
    }

    localStorage.setItem('userData', JSON.stringify({ name, role, avatarUrl }));
}

// ===== NAVIGATION =====
function goToSettings() {
    alert('Chuyển đến cài đặt');
}

function goToHistory() {
    alert('Chuyển đến lịch sử tư vấn');
}

function goToAppointments() {
    alert('Chuyển đến lịch hẹn');
}

// ===== SMOOTH SCROLL =====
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
