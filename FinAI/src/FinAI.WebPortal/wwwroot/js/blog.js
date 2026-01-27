function renderBlogPosts(posts) {
    const blogGrid = document.getElementById('blogGrid');

    blogGrid.innerHTML = posts.map(post => `
        <div class="blog-card" data-category="${post.category}" onclick="goToBlogDetail(${post.postId})">
            <img src="${post.featuredImageUrl}" alt="${post.title}" class="blog-image">
            <div class="blog-content">
                <span class="blog-category">${post.categoryName}</span>
                <h3 class="blog-title">${post.title}</h3>
                <p class="blog-excerpt">${post.excerpt}</p>
                <div class="blog-meta">
                    <div class="blog-author">
                        <div class="author-info">
                            <span class="author-name">${post.authorName}</span>
                            <span class="blog-date">${post.publishedAt}</span>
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

// Sửa lại hàm này để return về postId
async function loadFeaturedPost() {
    try {
        const response = await fetch('/Blog/GetFeaturedPost');
        if (!response.ok) return null; // Trả về null nếu lỗi

        const result = await response.json();

        if (!result.success || !result.data) {
            const featuredCard = document.getElementById('featuredCard');
            if (featuredCard) featuredCard.style.display = 'none';
            return null;
        }

        const post = result.data;
        const featuredCard = document.getElementById('featuredCard');

        if (featuredCard) {
            featuredCard.innerHTML = `
                <div class="featured-image-wrapper">
                    <img src="${post.featuredImageUrl || '/assets/img/default-blog.jpg'}" alt="${post.title}" class="featured-image">
                </div>
                <div class="featured-content">
                    <span class="featured-badge">🔥 BÀI VIẾT NỔI BẬT</span>
                    <h2 class="featured-title">${post.title}</h2>
                    <p class="featured-excerpt">${post.excerpt}</p>
                    <a href="/Blog/Detail/${post.postId}" class="read-more-btn">Đọc Tiếp →</a>
                </div>
            `;
            featuredCard.style.display = 'flex';
        }

        // QUAN TRỌNG: Trả về ID bài viết để dùng cho việc lọc
        return post.postId;

    } catch (err) {
        console.error("Lỗi tải bài nổi bật:", err);
        return null;
    }
}

// Navigate to blog detail
function goToBlogDetail(id) {
    window.location.href = `/Blog/Detail/id=${id}`;
}

// Thêm tham số excludeId (mặc định là null)
async function fetchBlogPosts(excludeId = null) {
    try {
        // Lấy danh sách bài viết từ server
        const response = await fetch('/Blog/GetPosts');
        let posts = await response.json();

        // LOGIC SỬA LỖI Ở ĐÂY:
        // Nếu có excludeId, lọc bài viết đó ra khỏi danh sách
        if (excludeId) {
            posts = posts.filter(post =>
                // Kiểm tra cả id và postId đề phòng tên biến khác nhau
                (post.id !== excludeId) && (post.postId !== excludeId)
            );
        }

        renderBlogPosts(posts);
    } catch (error) {
        console.error("Lỗi tải danh sách bài viết:", error);
    }
}

// Initial render
fetchBlogPosts();

// Filter functionality (gọi lại API nếu muốn filter phía server)
document.querySelectorAll('.filter-tab').forEach(tab => {
    tab.addEventListener('click', async function () {
        document.querySelectorAll('.filter-tab').forEach(t => t.classList.remove('active'));
        this.classList.add('active');

        const category = this.dataset.category;
        let url = '/Blog/GetPosts';
        if (category !== 'all') {
            url += `?categoryFilter=${encodeURIComponent(category)}`;
        }
        const response = await fetch(url);
        const posts = await response.json();
        renderBlogPosts(posts);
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

window.addEventListener('DOMContentLoaded', async () => {
    // 1. Chờ load xong bài nổi bật và lấy ID của nó
    const featuredId = await loadFeaturedPost();

    // 2. Load danh sách bài viết, truyền ID bài nổi bật vào để loại bỏ
    await fetchBlogPosts(featuredId);

    // Các hàm khởi tạo khác
    const savedTheme = localStorage.getItem('theme');
    // ... code theme cũ của bạn ...
});
