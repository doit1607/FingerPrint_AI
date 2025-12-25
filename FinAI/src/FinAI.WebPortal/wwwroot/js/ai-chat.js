let selectedFile = null;

function goBack() {
    window.history.back();
}

function getCurrentTime() {
    const now = new Date();
    return now.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
}

function autoResize(textarea) {
    textarea.style.height = 'auto';
    textarea.style.height = Math.min(textarea.scrollHeight, 150) + 'px';
}

function handleKeyPress(event) {
    if (event.key === 'Enter' && !event.shiftKey) {
        event.preventDefault();
        sendMessage();
    }
}

function sendQuickMessage(message) {
    document.getElementById('chatInput').value = message;
    sendMessage();
}

function addMessage(text, isUser = false) {
    const messagesContainer = document.getElementById('chatMessages');
    const welcomeMsg = messagesContainer.querySelector('.welcome-message');
    if (welcomeMsg) {
        welcomeMsg.remove();
    }

    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${isUser ? 'user' : 'ai'}`;

    // If text contains HTML (from backend), render it directly
    const messageTextClass = isUser ? 'message-text' : 'message-text ai-response';
    
    messageDiv.innerHTML = `
        <div class="message-avatar">${isUser ? '👤' : '🤖'}</div>
        <div class="message-content">
            <div class="${messageTextClass}">${text}</div>
            <div class="message-time">${getCurrentTime()}</div>
        </div>
    `;

    messagesContainer.appendChild(messageDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

function showTypingIndicator() {
    const messagesContainer = document.getElementById('chatMessages');
    const typingDiv = document.createElement('div');
    typingDiv.className = 'message ai';
    typingDiv.id = 'typingIndicator';

    typingDiv.innerHTML = `
        <div class="message-avatar">🤖</div>
        <div class="typing-indicator active">
            <div class="typing-dot"></div>
            <div class="typing-dot"></div>
            <div class="typing-dot"></div>
        </div>
    `;

    messagesContainer.appendChild(typingDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

function removeTypingIndicator() {
    const indicator = document.getElementById('typingIndicator');
    if (indicator) {
        indicator.remove();
    }
}

async function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    if (!message && !selectedFile) return;

    let fullMessage = message;
    if (selectedFile) {
        fullMessage += ` [Đã gửi file: ${selectedFile.name}]`;
    }

    // Add user message
    addMessage(fullMessage, true);
    input.value = '';
    input.style.height = 'auto';

    if (selectedFile) {
        removeFile();
    }

    const sendBtn = document.getElementById('sendBtn');
    sendBtn.disabled = true;
    showTypingIndicator();

    try {
        // Call WebPortal Controller which then calls Backend API
        const response = await fetch('/AIChat/SendMessage', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ message: message })
        });

        removeTypingIndicator();

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const data = await response.json();

        if (data.success) {
            // Backend returns HTML formatted response
            addMessage(data.message, false);

            // Check if should show quick actions
            if (message.toLowerCase().includes('đặt lịch') ||
                message.toLowerCase().includes('booking') ||
                message.toLowerCase().includes('hẹn')) {
                setTimeout(() => {
                    addQuickActions();
                }, 500);
            }
        } else {
            addMessage(`<div class="error-message">⚠️ ${data.error || 'Đã xảy ra lỗi. Vui lòng thử lại.'}</div>`, false);
        }
    } catch (error) {
        removeTypingIndicator();
        console.error('Error:', error);
        
        // Show user-friendly error message
        addMessage(`<div class="error-message">❌ Không thể kết nối đến server. Vui lòng kiểm tra:<br/>
            • Backend API đang chạy chưa?<br/>
            • Port có đúng không?<br/>
            • Kết nối mạng có ổn định?</div>`, false);
    } finally {
        sendBtn.disabled = false;
    }
}

function addQuickActions() {
    const messagesContainer = document.getElementById('chatMessages');
    const actionsDiv = document.createElement('div');
    actionsDiv.className = 'quick-actions';

    actionsDiv.innerHTML = `
        <button class="quick-btn" onclick="sendQuickMessage('Gói cơ bản')">💎 Gói cơ bản</button>
        <button class="quick-btn" onclick="sendQuickMessage('Gói tiêu chuẩn')">⭐ Gói tiêu chuẩn</button>
        <button class="quick-btn" onclick="sendQuickMessage('Gói VIP')">🏆 Gói VIP</button>
        <button class="quick-btn" onclick="sendQuickMessage('Tư vấn cho trẻ em')">👶 Tư vấn trẻ em</button>
    `;

    messagesContainer.appendChild(actionsDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

function handleFileSelect(event) {
    const file = event.target.files[0];
    if (!file) return;

    selectedFile = file;

    const preview = document.getElementById('filePreview');
    const fileName = document.getElementById('fileName');
    const fileSize = document.getElementById('fileSize');

    fileName.textContent = file.name;
    fileSize.textContent = (file.size / (1024 * 1024)).toFixed(2) + ' MB';

    preview.classList.add('active');
}

function removeFile() {
    selectedFile = null;
    document.getElementById('filePreview').classList.remove('active');
    document.getElementById('fileInput').value = '';
}

document.addEventListener('DOMContentLoaded', () => {
    const chatInput = document.getElementById('chatInput');
    if (chatInput) {
        chatInput.focus();
    }
});

// Sidebar Functions
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const toggle = document.getElementById('sidebarToggle');
    const overlay = document.getElementById('sidebarOverlay');

    sidebar.classList.toggle('active');
    toggle.classList.toggle('active');
    overlay.classList.toggle('active');

    if (sidebar.classList.contains('active')) {
        toggle.innerHTML = '✕';
    } else {
        toggle.innerHTML = '☰';
    }
}

function startNewChat() {
    if (confirm('Bạn có muốn bắt đầu cuộc trò chuyện mới? Cuộc trò chuyện hiện tại sẽ được lưu vào lịch sử.')) {
        const messagesContainer = document.getElementById('chatMessages');
        messagesContainer.innerHTML = `
            <div class="welcome-message">
                <h3>👋 Xin chào! Tôi là AI Assistant</h3>
                <p>Tôi có thể giúp bạn tìm hiểu về sinh trắc học vân tay, phân tích tính cách và định hướng nghề nghiệp</p>

                <div class="feature-list">
                    <div class="feature-item">
                        <div class="feature-icon">🔍</div>
                        <h4>Phân Tích Vân Tay</h4>
                        <p>Giải thích ý nghĩa các loại vân tay và đặc điểm</p>
                    </div>
                    <div class="feature-item">
                        <div class="feature-icon">🎯</div>
                        <h4>Định Hướng Nghề Nghiệp</h4>
                        <p>Tư vấn nghề nghiệp phù hợp với năng lực</p>
                    </div>
                    <div class="feature-item">
                        <div class="feature-icon">💡</div>
                        <h4>Tư Vấn Tâm Lý</h4>
                        <p>Phân tích tính cách và điểm mạnh</p>
                    </div>
                    <div class="feature-item">
                        <div class="feature-icon">📊</div>
                        <h4>Báo Cáo Chi Tiết</h4>
                        <p>Giải thích các chỉ số trong báo cáo</p>
                    </div>
                </div>

                <div class="suggestions">
                    <div class="suggestion-chip" onclick="sendQuickMessage('Sinh trắc học vân tay là gì?')">
                        Sinh trắc học vân tay là gì?
                    </div>
                    <div class="suggestion-chip" onclick="sendQuickMessage('Các loại vân tay có ý nghĩa gì?')">
                        Các loại vân tay có ý nghĩa gì?
                    </div>
                    <div class="suggestion-chip" onclick="sendQuickMessage('Làm sao để phân tích vân tay?')">
                        Làm sao để phân tích vân tay?
                    </div>
                    <div class="suggestion-chip" onclick="sendQuickMessage('Định hướng nghề nghiệp qua vân tay')">
                        Định hướng nghề nghiệp qua vân tay
                    </div>
                </div>
            </div>
        `;

        if (window.innerWidth <= 768) {
            toggleSidebar();
        }
    }
}

function toggleSetting(element) {
    element.classList.toggle('active');
}

function goToProfile() {
    alert('Chuyển đến trang cá nhân');
}

// Load conversation
document.querySelectorAll('.conversation-item').forEach(item => {
    item.addEventListener('click', function () {
        document.querySelectorAll('.conversation-item').forEach(i => {
            i.classList.remove('active');
        });

        this.classList.add('active');

        if (window.innerWidth <= 768) {
            toggleSidebar();
        }

        const title = this.querySelector('.conversation-title').textContent;
        console.log('Đang tải cuộc trò chuyện: ' + title);
    });
});

// Close sidebar when clicking outside on mobile
document.addEventListener('click', function (event) {
    const sidebar = document.getElementById('sidebar');
    const toggle = document.getElementById('sidebarToggle');

    if (window.innerWidth <= 768 &&
        sidebar.classList.contains('active') &&
        !sidebar.contains(event.target) &&
        !toggle.contains(event.target)) {
        toggleSidebar();
    }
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

// Mobile Menu Toggle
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

// Close mobile menu when clicking outside
document.addEventListener('click', function (event) {
    const navLinks = document.getElementById('navLinks');
    const menuToggle = document.getElementById('mobileMenuToggle');
    const nav = document.querySelector('nav');

    if (nav && !nav.contains(event.target) && navLinks && navLinks.classList.contains('active')) {
        closeMobileMenu();
    }
});

// Theme Toggle
function toggleTheme() {
    const body = document.body;
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle?.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        if (themeIcon) themeIcon.textContent = '☀️';
        if (logoImg) logoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        if (themeIcon) themeIcon.textContent = '🌙';
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1)';
        });
    }
}

window.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle?.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        if (themeIcon) themeIcon.textContent = '☀️';
        if (logoImg) logoImg.src = '/assets/img/logo_chuden.png';
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        if (logoImg) logoImg.src = '/assets/img/logo_chutrang.png';
    }

    const userData = localStorage.getItem('userData');
    if (userData) {
        const user = JSON.parse(userData);
        simulateLogin(user.name, user.role, user.avatarUrl);
    }

    const chatInput = document.getElementById('chatInput');
    if (chatInput) {
        chatInput.focus();
    }
});

// Login/Logout Functions
function handleLogin() {
    window.location.href = 'login.html';
}

function handleLogout() {
    if (confirm('Bạn có chắc chắn muốn đăng xuất?')) {
        const loginBtn = document.getElementById('loginBtn');
        const userProfile = document.getElementById('userProfile');
        
        if (loginBtn) loginBtn.style.display = 'block';
        if (userProfile) userProfile.style.display = 'none';
        localStorage.removeItem('userData');
        alert('Đã đăng xuất thành công!');
    }
}

function simulateLogin(name, role, avatarUrl = '') {
    const loginBtn = document.getElementById('loginBtn');
    const userProfile = document.getElementById('userProfile');
    const userName = document.getElementById('userName');
    const userRole = document.getElementById('userRole');
    const avatarImg = document.getElementById('avatarImg');
    const avatarPlaceholder = document.getElementById('avatarPlaceholder');

    if (loginBtn) loginBtn.style.display = 'none';
    if (userProfile) userProfile.style.display = 'flex';
    if (userName) userName.textContent = name;
    if (userRole) userRole.textContent = role;

    if (avatarUrl && avatarImg && avatarPlaceholder) {
        avatarImg.src = avatarUrl;
        avatarImg.style.display = 'block';
        avatarPlaceholder.style.display = 'none';
    } else if (avatarPlaceholder) {
        avatarPlaceholder.textContent = name.charAt(0).toUpperCase();
    }

    localStorage.setItem('userData', JSON.stringify({ name, role, avatarUrl }));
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
