// ===== SERVICES DATA =====
let services = [];

// ===== LOAD SERVICES FROM API =====
async function loadServicesFromAPI() {
    try {
        const response = await fetch('/Service/GetServices');
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        const data = await response.json();
        
        console.log('✅ Services loaded from API:', data);
        
        // Transform API data to match UI format
        services = data.map(service => {
            // Features is now already an array from API
            const features = Array.isArray(service.features) 
                ? service.features 
                : [];
            
            console.log('Service:', service.serviceName, 'Features:', features);
            
            return {
                id: service.serviceId,
                icon: service.iconClass || '⭐',
                title: service.serviceName,
                description: service.description || '',
                features: features,
                price: formatPrice(service.price),
                unit: service.currency || 'VNĐ',
                popular: service.isPopular
            };
        });
        
        console.log('✅ Transformed services:', services);
        renderServices();
    } catch (error) {
        console.error('❌ Error loading services:', error);
        loadDefaultServices();
        renderServices();
    }
}

// ===== FORMAT PRICE =====
function formatPrice(price) {
    return new Intl.NumberFormat('vi-VN').format(price);
}

// ===== FALLBACK DEFAULT SERVICES =====
function loadDefaultServices() {
    console.log('⚠️ Using default services (API failed)');
    services = [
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
}

// ===== RENDER SERVICES =====
function renderServices() {
    const servicesGrid = document.getElementById('servicesGrid');
    if (!servicesGrid) {
        console.error('❌ servicesGrid element not found');
        return;
    }
    
    console.log(`✅ Rendering ${services.length} services`);
    
    servicesGrid.innerHTML = services.map(service => {
        const featuresHtml = service.features && service.features.length > 0
            ? service.features.map(feature => `<li>${feature}</li>`).join('')
            : '<li>Đang cập nhật...</li>';
        
        return `
        <div class="service-card">
            ${service.popular ? '<span class="popular-badge">🔥 PHỔ BIẾN NHẤT</span>' : ''}
            <div class="service-header">
                <div class="service-icon">${service.icon}</div>
                <h2 class="service-title">${service.title}</h2>
                <p class="service-description">${service.description}</p>
            </div>
            <div class="service-body">
                <ul class="service-features">
                    ${featuresHtml}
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
        `;
    }).join('');

    setTimeout(() => {
        animateServiceCards();
    }, 100);
}

// Initial load
document.addEventListener('DOMContentLoaded', () => {
    loadServicesFromAPI();
});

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
    if (header && window.scrollY > 50) {
        header.classList.add('scrolled');
    } else if (header) {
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
    const themeIcon = themeToggle?.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');
    const footerLogoImg = document.getElementById('footerLogoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        if (themeIcon) themeIcon.textContent = '☀️';
        if (logoImg) logoImg.src = '/assets/img/logo_chuden.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        if (themeIcon) themeIcon.textContent = '🌙';
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chutrang.png';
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
    const themeIcon = themeToggle?.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');
    const footerLogoImg = document.getElementById('footerLogoImg');

    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        if (themeIcon) themeIcon.textContent = '☀️';
        if (logoImg) logoImg.src = '/assets/img/logo_chuden.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chuden.png';
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chutrang.png';
    }
});

// ===== MOBILE MENU =====
function toggleMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    if (navLinks) navLinks.classList.toggle('active');
    if (menuToggle) menuToggle.classList.toggle('active');
}

function closeMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    if (navLinks) navLinks.classList.remove('active');
    if (menuToggle) menuToggle.classList.remove('active');
}

document.addEventListener('click', function (event) {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    const nav = document.querySelector('nav');

    if (nav && !nav.contains(event.target) && navLinks?.classList.contains('active')) {
        closeMobileMenu();
    }
});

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
