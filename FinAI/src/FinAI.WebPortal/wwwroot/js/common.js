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
        shapes.forEach(shape => shape.style.filter = 'brightness(1.3)');
    } else {
        if (themeIcon) themeIcon.textContent = '🌙';
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach(shape => shape.style.filter = 'brightness(1)');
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
        shapes.forEach(shape => shape.style.filter = 'brightness(1.3)');
    } else {
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        if (footerLogoImg) footerLogoImg.src = '/assets/img/logo_chutrang.png';
    }
});

// ===== MOBILE MENU =====
function toggleMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    navLinks?.classList.toggle('active');
    menuToggle?.classList.toggle('active');
}

function closeMobileMenu() {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    navLinks?.classList.remove('active');
    menuToggle?.classList.remove('active');
}

// ===== HEADER SCROLL EFFECT =====
window.addEventListener('scroll', () => {
    const header = document.getElementById('header');
    if (window.scrollY > 50) {
        header?.classList.add('scrolled');
    } else {
        header?.classList.remove('scrolled');
    }
});