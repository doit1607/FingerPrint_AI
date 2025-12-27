let selectedFile = null;
let selectedImageBase64 = null;
let selectedImage = null;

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

// ✅ CONSOLIDATED: Chỉ giữ 1 hàm addMessage
function addMessage({ text = '', imageBase64 = null }, isUser = false) {
    const messagesContainer = document.getElementById('chatMessages');
    
    // Remove welcome message khi có tin nhắn đầu tiên
    const welcomeMsg = messagesContainer.querySelector('.welcome-message');
    if (welcomeMsg && (isUser || messagesContainer.querySelectorAll('.message').length === 0)) {
        welcomeMsg.remove();
    }

    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${isUser ? 'user' : 'ai'}`;

    let imageHtml = '';
    if (imageBase64) {
        imageHtml = `
            <div class="chat-image">
                <img src="data:image/png;base64,${imageBase64}" 
                     alt="Uploaded image"
                     onclick="openImageModal(this.src)" />
            </div>
        `;
    }

    // User: escape HTML, AI: giữ nguyên HTML
    const contentHtml = isUser 
        ? escapeHtml(text).replace(/\n/g, '<br>')
        : text;

    messageDiv.innerHTML = `
        <div class="message-avatar">${isUser ? '👤' : '🤖'}</div>
        <div class="message-content ${!isUser ? 'ai-content-wrapper' : ''}">
            ${imageHtml}
            ${text ? `<div class="message-text">${contentHtml}</div>` : ''}
            <div class="message-time">${getCurrentTime()}</div>
        </div>
    `;

    messagesContainer.appendChild(messageDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

// Image modal viewer
function openImageModal(src) {
    const modal = document.createElement('div');
    modal.className = 'image-modal';
    modal.innerHTML = `
        <div class="modal-backdrop" onclick="this.parentElement.remove()">
            <img src="${src}" alt="Full size image">
            <button class="close-modal">✕</button>
        </div>
    `;
    document.body.appendChild(modal);
}

function escapeHtml(str) {
    const div = document.createElement('div');
    div.textContent = str;
    return div.innerHTML;
}

function showTypingIndicator() {
    const messagesContainer = document.getElementById('chatMessages');
    const typingDiv = document.createElement('div');
    typingDiv.className = 'message ai';
    typingDiv.id = 'typingIndicator';

    typingDiv.innerHTML = `
        <div class="message-avatar">🤖</div>
        <div class="message-content">
            <div class="typing-indicator active">
                <div class="typing-dot"></div>
                <div class="typing-dot"></div>
                <div class="typing-dot"></div>
            </div>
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

// ✅ FIXED: Hàm sendMessage chính
async function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    // ✅ FIXED: Cho phép gửi chỉ ảnh (không cần text)
    if (!message && !selectedImage) {
        console.log('No message or image to send');
        return;
    }

    // ✅ FIXED: Hiển thị message rỗng nếu chỉ có ảnh
    const displayMessage = message || ''; // Không cần text khi có ảnh

    // Hiển thị tin nhắn của user
    addMessage({ 
        text: displayMessage, 
        imageBase64: selectedImage 
    }, true);

    // Clear input
    input.value = '';
    input.style.height = 'auto';

    // Disable nút gửi
    const sendBtn = document.getElementById('sendBtn');
    if (sendBtn) sendBtn.disabled = true;

    showTypingIndicator();

    try {
        const url = selectedImage 
            ? '/AIChat/SendMessageWithImage' 
            : '/AIChat/SendMessage';
        
        // ✅ FIXED: Gửi message rỗng nếu chỉ có ảnh
        const payload = selectedImage 
            ? { 
                message: message || '', // Cho phép rỗng
                imageBase64: selectedImage 
              }
            : { message: message };

        console.log('Sending to:', url);
        console.log('Payload:', { 
            message: payload.message, 
            hasImage: !!payload.imageBase64 
        });

        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(payload)
        });

        console.log('Response status:', response.status);

        const data = await response.json();
        console.log('Response data:', data);
        
        removeTypingIndicator();

        if (data.success) {
            addMessage({ text: data.message }, false);
        } else {
            addMessage({ text: '⚠️ ' + (data.error || 'Có lỗi xảy ra') }, false);
        }
    } catch (err) {
        console.error('Error:', err);
        removeTypingIndicator();
        addMessage({ text: '❌ Không thể kết nối server: ' + err.message }, false);
    } finally {
        // Reset state
        selectedImage = null;
        selectedImageBase64 = null;
        selectedFile = null;
        removeFile();
        if (sendBtn) sendBtn.disabled = false;
    }
}

// ✅ FIXED: Đổi tên hàm cho khớp với HTML
function handleFileSelect(event) {
    const file = event.target.files[0];
    if (!file) {
        selectedImage = null;
        selectedFile = null;
        return;
    }

    // Kiểm tra loại file
    if (!file.type.startsWith('image/')) {
        alert('Vui lòng chọn file ảnh');
        event.target.value = '';
        return;
    }

    // Kiểm tra kích thước (giới hạn 5MB)
    if (file.size > 5 * 1024 * 1024) {
        alert('Ảnh không được vượt quá 5MB');
        event.target.value = '';
        return;
    }

    selectedFile = file;

    // Chuyển đổi ảnh sang base64
    const reader = new FileReader();
    reader.onload = function(e) {
        selectedImage = e.target.result.split(',')[1]; // Lấy phần base64
        selectedImageBase64 = selectedImage; // Sync
        
        console.log('Image loaded, size:', selectedImage.length, 'bytes (base64)');
        
        showFilePreview(e.target.result, file);
    };
    reader.readAsDataURL(file);
}

// ✅ FIXED: Hiển thị preview với HTML có sẵn
function showFilePreview(imageUrl, file) {
    const previewContainer = document.getElementById('filePreview');
    const previewImage = document.getElementById('previewImage');
    const fileName = document.getElementById('fileName');
    const fileSize = document.getElementById('fileSize');

    if (previewContainer && previewImage) {
        previewImage.src = imageUrl;
        if (fileName) fileName.textContent = file.name;
        if (fileSize) fileSize.textContent = formatFileSize(file.size);
        
        previewContainer.style.display = 'flex';
    }
}

// Format file size
function formatFileSize(bytes) {
    if (bytes < 1024) return bytes + ' B';
    if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB';
    return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
}

// ✅ FIXED: Xóa file preview
function removeFile() {
    selectedImage = null;
    selectedImageBase64 = null;
    selectedFile = null;
    
    const previewContainer = document.getElementById('filePreview');
    if (previewContainer) {
        previewContainer.style.display = 'none';
    }
    
    const previewImage = document.getElementById('previewImage');
    if (previewImage) {
        previewImage.src = '';
    }
    
    const fileInput = document.getElementById('fileInput');
    if (fileInput) {
        fileInput.value = '';
    }
}

// Sidebar Functions
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const toggle = document.getElementById('sidebarToggle');
    const overlay = document.getElementById('sidebarOverlay');

    sidebar.classList.toggle('active');
    toggle.classList.toggle('active');
    overlay.classList.toggle('active');

    // Update toggle icon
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

        // Clear image state
        removeFile();

        // Close sidebar on mobile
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

    // Load theme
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

    // Check if user is logged in
    const userData = localStorage.getItem('userData');
    if (userData) {
        const user = JSON.parse(userData);
        simulateLogin(user.name, user.role, user.avatarUrl);
    }

    // Focus on chat input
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

// Simulate login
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

// Navigation functions
function goToSettings() {
    alert('Chuyển đến cài đặt');
}

function goToHistory() {
    alert('Chuyển đến lịch sử tư vấn');
}

function goToAppointments() {
    alert('Chuyển đến lịch hẹn');
}