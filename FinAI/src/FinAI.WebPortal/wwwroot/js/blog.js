// Blog data
const blogPosts = [
    {
        id: 1,
        category: 'sinh-trac',
        categoryName: 'Sinh Trắc Học',
        title: '10 Điều Bạn Chưa Biết Về Vân Tay',
        excerpt: 'Những sự thật thú vị về vân tay mà có thể bạn chưa từng nghe. Từ khoa học cho đến ứng dụng thực tế trong cuộc sống.',
        author: 'TS. Nguyễn Mai',
        date: '15/01/2025',
        readTime: '5 phút đọc',
        image: 'https://images.unsplash.com/photo-1530497610245-94d3c16cda28?w=800&h=600&fit=crop'
    },
    {
        id: 2,
        category: 'nghe-nghiep',
        categoryName: 'Nghề Nghiệp',
        title: 'Chọn Nghề Phù Hợp: Bí Quyết Từ Sinh Trắc Học',
        excerpt: 'Làm thế nào để tìm được con đường sự nghiệp phù hợp với năng lực bẩm sinh? Khám phá phương pháp khoa học giúp bạn đưa ra quyết định đúng đắn.',
        author: 'ThS. Hoàng Anh',
        date: '12/01/2025',
        readTime: '7 phút đọc',
        image: 'https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=800&h=600&fit=crop'
    },
    {
        id: 3,
        category: 'giao-duc',
        categoryName: 'Giáo Dục',
        title: 'Hiểu Con Qua Vân Tay: Phương Pháp Giáo Dục Hiệu Quả',
        excerpt: 'Mỗi đứa trẻ đều có những đặc điểm riêng. Tìm hiểu cách giáo dục phù hợp với từng tính cách để con phát triển tối ưu nhất.',
        author: 'PGS. Trần Linh',
        date: '10/01/2025',
        readTime: '6 phút đọc',
        image: 'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=800&h=600&fit=crop'
    },
    {
        id: 4,
        category: 'phat-trien',
        categoryName: 'Phát Triển',
        title: 'Khai Phá Tiềm Năng Ẩn: Hành Trình Tự Khám Phá',
        excerpt: 'Bạn có biết mình giỏi gì? Khám phá những tài năng ẩn giấu và cách phát triển chúng một cách hiệu quả nhất.',
        author: 'TS. Lê Quang',
        date: '08/01/2025',
        readTime: '8 phút đọc',
        image: 'https://images.unsplash.com/photo-1522202176988-66273c2fd55f?w=800&h=600&fit=crop'
    },
    {
        id: 5,
        category: 'kien-thuc',
        categoryName: 'Khoa Học',
        title: 'Khoa Học Đằng Sau Sinh Trắc Học Vân Tay',
        excerpt: 'Tìm hiểu cơ sở khoa học, nghiên cứu và bằng chứng về mối liên hệ giữa vân tay và não bộ từ các chuyên gia hàng đầu.',
        author: 'GS. Phạm Tuấn',
        date: '05/01/2025',
        readTime: '10 phút đọc',
        image: 'https://images.unsplash.com/photo-1532094349884-543bc11b234d?w=800&h=600&fit=crop'
    },
    {
        id: 6,
        category: 'sinh-trac',
        categoryName: 'Sinh Trắc Học',
        title: 'Vân Tay Và Tính Cách: Có Liên Hệ Không?',
        excerpt: 'Phân tích mối quan hệ giữa các loại vân tay và đặc điểm tính cách, dựa trên nghiên cứu khoa học và thống kê thực tế.',
        author: 'ThS. Bùi Lan',
        date: '03/01/2025',
        readTime: '6 phút đọc',     
        image: 'https://images.unsplash.com/photo-1516280440614-37939bbacd81?w=800&h=600&fit=crop'
    }
];

// Render blog posts
function renderBlogPosts(posts) {
    const blogGrid = document.getElementById('blogGrid');
    if (!blogGrid) return;

    blogGrid.innerHTML = posts.map(post => `
        <div class="blog-card" data-category="${post.category}" onclick="goToBlogDetail(${post.id})">
            <img src="${post.image}" alt="${post.title}" class="blog-image">
            <div class="blog-content">
                <span class="blog-category">${post.categoryName}</span>
                <h3 class="blog-title">${post.title}</h3>
                <p class="blog-excerpt">${post.excerpt}</p>
                <div class="blog-meta">
                    <div class="blog-author">
                        <div class="author-avatar">${post.author.charAt(0)}</div>
                        <div class="author-info">
                            <span class="author-name">${post.author}</span>
                            <span class="blog-date">${post.date}</span>
                        </div>
                    </div>
                    <span class="read-time">📖 ${post.readTime}</span>
                </div>
            </div>
        </div>
    `).join('');

    // Trigger animations
    setTimeout(() => animateBlogCards(), 100);
}

// Navigate to blog detail
function goToBlogDetail(id) {
    window.location.href = `/Blog/Detail?id=${id}`;
}

// Initial render
renderBlogPosts(blogPosts);

// Filter functionality
document.querySelectorAll('.filter-tab').forEach(tab => {
    tab.addEventListener('click', function () {
        document.querySelectorAll('.filter-tab').forEach(t => t.classList.remove('active'));
        this.classList.add('active');

        const category = this.dataset.category;
        if (category === 'all') {
            renderBlogPosts(blogPosts);
        } else {
            const filtered = blogPosts.filter(post => post.category === category);
            renderBlogPosts(filtered);
        }
    });
});

// Header scroll effect
window.addEventListener('scroll', () => {
    const header = document.getElementById('header');
    if (header && window.scrollY > 50) {
        header.classList.add('scrolled');
    } else if (header) {
        header.classList.remove('scrolled');
    }
});

// Theme Toggle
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

// Load saved theme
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

// Mobile Menu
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

// Animations
function animateBlogCards() {
    const blogCards = document.querySelectorAll('.blog-card');
    blogCards.forEach((card, index) => {
        setTimeout(() => {
            card.classList.add('animate');
        }, index * 100);
    });
}

function initScrollAnimations() {
    const revealElements = document.querySelectorAll('.reveal, .reveal-left, .reveal-right, .reveal-scale');
    const revealObserver = new IntersectionObserver((entries) => {
        entries.forEach((entry, index) => {
            if (entry.isIntersecting) {
                setTimeout(() => {
                    entry.target.classList.add('active');
                }, index * 100);
                revealObserver.unobserve(entry.target);
            }
        });
    }, {
        threshold: 0.15,
        rootMargin: '0px 0px -50px 0px'
    });

    revealElements.forEach(el => revealObserver.observe(el));
}

function animateElements() {
    const filterTabs = document.querySelectorAll('.filter-tab');
    filterTabs.forEach((tab, index) => {
        setTimeout(() => tab.classList.add('animate'), index * 100);
    });

    const featuredCard = document.querySelector('.featured-card');
    if (featuredCard) {
        setTimeout(() => featuredCard.classList.add('animate'), 400);
    }
}

// Initialize on load
window.addEventListener('load', () => {
    setTimeout(() => {
        initScrollAnimations();
        animateElements();
    }, 300);
});

// Smooth scroll
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
});
