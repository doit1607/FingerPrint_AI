// Blog data
const blogPosts = [
    {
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
        category: 'sinh-trac',
        categoryName: 'Sinh Trắc Học',
        title: 'Vân Tay Và Tính Cách: Có Liên Hệ Không?',
        excerpt: 'Phân tích mối quan hệ giữa các loại vân tay và đặc điểm tính cách, dựa trên nghiên cứu khoa học và thống kê thực tế.',
        author: 'ThS. Bùi Lan',
        date: '03/01/2025',
        readTime: '6 phút đọc',
        image: 'https://images.unsplash.com/photo-1516280440614-37939bbacd81?w=800&h=600&fit=crop'
    },
    {
        category: 'nghe-nghiep',
        categoryName: 'Nghề Nghiệp',
        title: 'Top 5 Ngành Nghề Phù Hợp Với Từng Loại Vân Tay',
        excerpt: 'Khám phá những ngành nghề được đề xuất dựa trên phân tích sinh trắc học và những câu chuyện thành công thực tế.',
        author: 'TS. Đặng Hải',
        date: '01/01/2025',
        readTime: '9 phút đọc',
        image: 'https://images.unsplash.com/photo-1553877522-43269d4ea984?w=800&h=600&fit=crop'
    },
    {
        category: 'phat-trien',
        categoryName: 'Phát Triển',
        title: 'Xây Dựng Lộ Trình Phát Triển Cá Nhân Hiệu Quả',
        excerpt: 'Hướng dẫn chi tiết cách tạo lập kế hoạch phát triển bản thân dựa trên những điểm mạnh và năng lực bẩm sinh của bạn.',
        author: 'PGS. Vũ Minh',
        date: '28/12/2024',
        readTime: '7 phút đọc',
        image: 'https://images.unsplash.com/photo-1552664730-d307ca884978?w=800&h=600&fit=crop'
    },
    {
        category: 'giao-duc',
        categoryName: 'Giáo Dục',
        title: 'Nuôi Dạy Con Theo Tính Cách: Kinh Nghiệm Thực Tế',
        excerpt: 'Chia sẻ từ những phụ huynh đã áp dụng thành công phương pháp giáo dục dựa trên phân tích sinh trắc học.',
        author: 'TS. Ngô Thu',
        date: '25/12/2024',
        readTime: '8 phút đọc',
        image: 'https://images.unsplash.com/photo-1427504494785-3a9ca7044f45?w=800&h=600&fit=crop'
    }
];

// Render blog posts
function renderBlogPosts(posts) {
    const blogGrid = document.getElementById('blogGrid');
    blogGrid.innerHTML = posts.map(post => `
	<div class="blog-card" data-category="${post.category}">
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

    // Add click event to cards
    document.querySelectorAll('.blog-card').forEach(card => {
        card.addEventListener('click', () => {
            alert('Mở bài viết chi tiết');
        });
    });
}

// Initial render
renderBlogPosts(blogPosts);

// Filter functionality
document.querySelectorAll('.filter-tab').forEach(tab => {
    tab.addEventListener('click', function () {
        // Update active state
        document.querySelectorAll('.filter-tab').forEach(t => t.classList.remove('active'));
        this.classList.add('active');

        // Filter posts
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
    if (window.scrollY > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
    }
});

// Theme Toggle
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

// Load saved theme - SỬA LẠI hàm này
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

// Mobile Menu Toggle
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

// Close mobile menu when clicking outside
document.addEventListener('click', function (event) {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    const nav = document.querySelector('nav');

    if (!nav.contains(event.target) && navLinks.classList.contains('active')) {
        closeMobileMenu();
    }
});

function handleLogin() {
    window.location.href = '/Authentication/Login'; // Redirect to login page
    // Example: Show logged in state (remove this in production)
    // simulateLogin('Nguyễn Văn A', 'Khách hàng VIP', 'https://i.pravatar.cc/150?img=12');
}

function handleLogout() {
    if (confirm('Bạn có chắc chắn muốn đăng xuất?')) {
        document.getElementById('loginBtn').style.display = 'block';
        document.getElementById('userProfile').style.display = 'none';
        localStorage.removeItem('userData');
        alert('Đã đăng xuất thành công!');
    }
}

// Simulate login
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

// Navigation functions
function goToProfile() {
    window.location.href = '/Profile.html';
}

function goToSettings() {
    alert('Chuyển đến cài đặt');
}

function goToHistory() {
    alert('Chuyển đến lịch sử tư vấn');
}

function goToAppointments() {
    alert('Chuyển đến lịch hẹn');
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

// Intersection Observer for animations
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -100px 0px'
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.animation = 'fadeInUp 0.8s ease forwards';
        }
    });
}, observerOptions);

// Observe elements - THAY THẾ ĐOẠN setTimeout
setTimeout(() => {
    document.querySelectorAll('.blog-card, .featured-card, .filter-tab').forEach(el => {
        observer.observe(el);
    });
}, 100);

// ===== LOADING SCREEN =====
window.addEventListener('load', () => {
    const loadingScreen = document.getElementById('loadingScreen');
    setTimeout(() => {
        loadingScreen.classList.add('hidden');
        // Trigger animations after loading
        setTimeout(() => {
            initScrollAnimations();
            animateElements();
        }, 300);
    }, 800); // Delay 800ms để hiển thị loading
});

// ===== SCROLL REVEAL ANIMATIONS =====
function initScrollAnimations() {
    const revealElements = document.querySelectorAll('.reveal, .reveal-left, .reveal-right, .reveal-scale');

    const revealObserver = new IntersectionObserver((entries) => {
        entries.forEach((entry, index) => {
            if (entry.isIntersecting) {
                setTimeout(() => {
                    entry.target.classList.add('active');
                }, index * 100); // Stagger effect
                revealObserver.unobserve(entry.target);
            }
        });
    }, {
        threshold: 0.15,
        rootMargin: '0px 0px -50px 0px'
    });

    revealElements.forEach(el => revealObserver.observe(el));
}

// ===== ANIMATE FILTER TABS =====
function animateElements() {
    const filterTabs = document.querySelectorAll('.filter-tab');
    filterTabs.forEach((tab, index) => {
        setTimeout(() => {
            tab.classList.add('animate');
        }, index * 100);
    });

    // Animate featured card
    const featuredCard = document.querySelector('.featured-card');
    if (featuredCard) {
        setTimeout(() => {
            featuredCard.classList.add('animate');
        }, 400);
    }
}

// ===== ANIMATE BLOG CARDS ON RENDER =====
function animateBlogCards() {
    const blogCards = document.querySelectorAll('.blog-card');
    blogCards.forEach((card, index) => {
        setTimeout(() => {
            card.classList.add('animate');
        }, index * 100); // Stagger animation
    });
}

// Update renderBlogPosts function
function renderBlogPosts(posts) {
    const blogGrid = document.getElementById('blogGrid');
    blogGrid.innerHTML = posts.map(post => `
	<div class="blog-card" data-category="${post.category}">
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

    // Add click events
    document.querySelectorAll('.blog-card').forEach(card => {
        card.addEventListener('click', () => {
            alert('Mở bài viết chi tiết');
        });
    });

    // Trigger animation
    setTimeout(() => {
        animateBlogCards();
    }, 100);
}

// ===== HEADER SCROLL EFFECT WITH ANIMATION =====
let lastScroll = 0;
window.addEventListener('scroll', () => {
    const header = document.getElementById('header');
    const currentScroll = window.pageYOffset;

    if (currentScroll > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
    }

    lastScroll = currentScroll;
});

// ===== SMOOTH SCROLL WITH EASING =====
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            const targetPosition = target.getBoundingClientRect().top + window.pageYOffset;
            const startPosition = window.pageYOffset;
            const distance = targetPosition - startPosition - 80; // Offset for header
            const duration = 1000;
            let start = null;

            function animation(currentTime) {
                if (start === null) start = currentTime;
                const timeElapsed = currentTime - start;
                const run = ease(timeElapsed, startPosition, distance, duration);
                window.scrollTo(0, run);
                if (timeElapsed < duration) requestAnimationFrame(animation);
            }

            function ease(t, b, c, d) {
                t /= d / 2;
                if (t < 1) return c / 2 * t * t + b;
                t--;
                return -c / 2 * (t * (t - 2) - 1) + b;
            }

            requestAnimationFrame(animation);
        }
    });
});
