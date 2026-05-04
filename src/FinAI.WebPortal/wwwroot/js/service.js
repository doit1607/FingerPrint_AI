let services = [];

async function loadServicesFromAPI() {
    try {
        const response = await fetch('/Service/GetServices');
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        const data = await response.json();
        
        console.log('✅ Services loaded from API:', data);
        
        services = data.map(service => {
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
                originalPrice: service.originalPrice ? formatPrice(service.originalPrice) : null,
                unit: service.currency || 'VNĐ',
                popular: service.isPopular,
                durationDay: service.durationDay,
                // Subscription info
                hasActiveSubscription: service.hasActiveSubscription,
                currentEndDate: service.currentEndDate,
                daysRemaining: service.daysRemaining
            };
        });
        
        console.log('✅ Transformed services:', services);
        renderServices();
    } catch (error) {
        console.error('❌ Error loading services:', error);
        renderServices();
    }
}

// ===== FORMAT PRICE =====
function formatPrice(price) {
    return new Intl.NumberFormat('vi-VN').format(price);
}


// ===== RENDER SERVICES =====
function renderServices() {
    const servicesGrid = document.getElementById('servicesGrid');
    if (!servicesGrid) {
        console.error('❌ servicesGrid element not found');
        return;
    }
    
    console.log(`✅ Rendering ${services.length} services`);
    
    // Sort services: Featured in the middle
    const featuredServices = services.filter(s => s.popular);
    const nonFeaturedServices = services.filter(s => !s.popular);
    
    // Arrange: non-featured, featured, non-featured
    let sortedServices = [];
    const halfNonFeatured = Math.floor(nonFeaturedServices.length / 2);
    
    sortedServices = [
        ...nonFeaturedServices.slice(0, halfNonFeatured),
        ...featuredServices,
        ...nonFeaturedServices.slice(halfNonFeatured)
    ];
    
    servicesGrid.innerHTML = sortedServices.map(service => {
        const featuresHtml = service.features && service.features.length > 0
            ? service.features.map(feature => `<li>${feature}</li>`).join('')
            : '<li>Đang cập nhật...</li>';
        
        // Button text based on subscription status
        let buttonText = 'Đăng Ký Ngay';
        let buttonClass = 'service-button';
        
        if (service.hasActiveSubscription) {
            buttonText = 'Gia Hạn';
            buttonClass = 'service-button renew';
        }
        
        const featuredClass = service.popular ? 'featured' : '';
        
        // Calculate discount percentage if original price exists
        let discountBadge = '';
        if (service.originalPrice) {
            const originalPriceNum = parseFloat(service.originalPrice.replace(/\./g, ''));
            const currentPriceNum = parseFloat(service.price.replace(/\./g, ''));
            const discountPercent = Math.round(((originalPriceNum - currentPriceNum) / originalPriceNum) * 100);
            if (discountPercent > 0) {
                discountBadge = `<span class="discount-badge">-${discountPercent}%</span>`;
            }
        }
        
        return `
        <div class="service-card ${featuredClass}">
            ${service.popular ? '<span class="popular-badge">⭐ PHỔ BIẾN NHẤT</span>' : ''}
            ${discountBadge}
            <div class="service-header">
                <h2 class="service-title">${service.title}</h2>
                <p class="service-description">${service.description}</p>
            </div>
            <div class="service-body">
                <ul class="service-features">
                    ${featuresHtml}
                </ul>
                <div class="service-price">
                    <div class="price-label">Chỉ từ</div>
                    ${service.originalPrice ? `<div class="price-original">${service.originalPrice} ${service.unit}</div>` : ''}
                    <div class="price-amount">${service.price}</div>
                    <div class="price-unit">${service.unit}</div>
                </div>
                <button class="${buttonClass}" onclick="bookService('${service.id}', ${service.hasActiveSubscription})">
                    ${buttonText}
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
function bookService(serviceId, isRenewal = false) {
    // Kiểm tra xem user đã đăng nhập chưa
    const token = localStorage.getItem('accessToken');
    if (!token) {
        // Chưa đăng nhập - chuyển đến trang login
        alert('Vui lòng đăng nhập để đăng ký dịch vụ');
        const returnUrl = encodeURIComponent(`/Payment/Index?serviceId=${serviceId}${isRenewal ? '&renewal=true' : ''}`);
        window.location.href = `/Authentication/Login?returnUrl=${returnUrl}`;
        return;
    }
    
    // Đã đăng nhập - tiếp tục
    if (isRenewal) {
        // Confirm renewal
        if (confirm('Bạn muốn gia hạn gói dịch vụ này?')) {
            window.location.href = `/Payment/Index?serviceId=${serviceId}&renewal=true`;
        }
    } else {
        window.location.href = `/Payment/Index?serviceId=${serviceId}`;
    }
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
