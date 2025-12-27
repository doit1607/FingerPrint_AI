let selectedFile = null;
let selectedImageBase64 = null;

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

function addMessage({ text = '', imageBase64 = null }, isUser = false) {
    const messagesContainer = document.getElementById('chatMessages');

    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${isUser ? 'user' : 'ai'}`;

    let imageHtml = '';
    if (imageBase64) {
        imageHtml = `
            <div class="chat-image">
                <img src="data:image/png;base64,${imageBase64}" 
                     onclick="openImage(this.src)" />
            </div>
        `;
    }

    messageDiv.innerHTML = `
        <div class="message-avatar">${isUser ? '👤' : '🤖'}</div>
        <div class="message-content">
            ${imageHtml}
            ${text ? `<div class="message-text">${escapeHtml(text).replace(/\n/g, '<br>')}</div>` : ''}
            <div class="message-time">${getCurrentTime()}</div>
        </div>
    `;

    messagesContainer.appendChild(messageDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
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

function getAIResponse(userMessage) {
    const lowerMessage = userMessage.toLowerCase();

    const responses = {
        'sinh trắc': 'Sinh trắc học vân tay là phương pháp khoa học phân tích các đặc điểm sinh học của con người thông qua hình dạng, đường vân và cấu trúc vân tay. Dựa trên nghiên cứu của khoa học não bộ, mỗi loại vân tay phản ánh một số đặc điểm tính cách, năng lực và khuynh hướng nghề nghiệp nhất định.\n\n🔬 Sinh trắc học vân tay có độ chính xác cao vì vân tay được hình thành từ khi thai nhi 13-19 tuần và không thay đổi suốt đời.',

        'loại vân': 'Có 3 loại vân tay chính:\n\n🌀 **Vân xoáy (Whorl)**: Người có tư duy sáng tạo, độc lập, thích khám phá. Phù hợp với nghề nghiệp sáng tạo như thiết kế, nghệ thuật, nghiên cứu.\n\n➰ **Vân tròn (Loop)**: Người linh hoạt, giao tiếp tốt, thích hợp hợp tác. Phù hợp với nghề kinh doanh, quản lý, quan hệ công chúng.\n\n🎯 **Vân cung (Arch)**: Người thực tế, có trách nhiệm, làm việc có hệ thống. Phù hợp với kỹ thuật, kế toán, quản lý dự án.',

        'phân tích': 'Quy trình phân tích vân tay chuyên nghiệp gồm:\n\n1️⃣ **Thu thập dữ liệu**: Quét 10 ngón tay bằng thiết bị chuyên dụng\n2️⃣ **Phân loại vân tay**: Xác định loại vân trên mỗi ngón\n3️⃣ **Phân tích chỉ số**: Tính toán các chỉ số trí thông minh đa dạng\n4️⃣ **Đánh giá tổng hợp**: Kết hợp với thông tin cá nhân\n5️⃣ **Tư vấn chuyên sâu**: Chuyên gia giải thích và tư vấn trực tiếp\n\n📊 Báo cáo chi tiết 50+ trang bao gồm tính cách, năng lực, định hướng nghề nghiệp.',

        'nghề nghiệp': 'Định hướng nghề nghiệp qua sinh trắc học vân tay dựa trên:\n\n💡 **Trí thông minh đa dạng**: Logic-Toán học, Ngôn ngữ, Không gian, Âm nhạc, Vận động, Tự nhiên, Xã hội, Nội tâm\n\n🎯 **Tính cách**: Hướng nội/ngoại, Logic/Cảm xúc, Lý luận/Trực giác\n\n⚡ **Năng lực**: Lãnh đạo, Sáng tạo, Phân tích, Giao tiếp\n\nVí dụ:\n- Vân xoáy cao: Nghệ thuật, Nghiên cứu, IT\n- Vân tròn cao: Marketing, Sales, HR\n- Vân cung cao: Kỹ thuật, Kế toán, Luật',

        'trẻ em': 'Phân tích sinh trắc vân tay cho trẻ em giúp:\n\n👶 **Hiểu rõ con sớm** (từ 3 tuổi):\n- Nhận diện tính cách bẩm sinh\n- Phát hiện năng khiếu tiềm ẩn\n- Xác định phong cách học tập\n\n📚 **Giáo dục đúng cách**:\n- Chọn phương pháp dạy phù hợp\n- Phát triển điểm mạnh\n- Hỗ trợ điểm yếu hiệu quả\n\n🎯 **Định hướng tương lai**:\n- Chọn hoạt động ngoại khóa\n- Lựa chọn trường học\n- Chuẩn bị cho sự nghiệp\n\n💖 Cha mẹ sẽ tự tin hơn trong việc nuôi dạy con!',

        'chính xác': 'Độ chính xác của sinh trắc học vân tay:\n\n✅ **Cơ sở khoa học**:\n- Vân tay hình thành từ tuần thứ 13-19 của thai kỳ\n- Không thay đổi suốt đời (trừ trường hợp tai nạn nghiêm trọng)\n- Liên quan đến sự phát triển của não bộ\n\n📊 **Độ tin cậy**:\n- 98% độ chính xác về phân loại vân tay\n- 85-90% phù hợp với tính cách thực tế\n- Được nghiên cứu và ứng dụng tại 50+ quốc gia\n\n⚠️ **Lưu ý**: Kết quả cần kết hợp với yếu tố môi trường, giáo dục để có đánh giá chính xác nhất.',

        'giá': 'Bảng giá dịch vụ phân tích sinh trắc học:\n\n💎 **Gói cơ bản** - 1.500.000đ:\n- Quét và phân tích vân tay\n- Báo cáo cơ bản 30 trang\n- Tư vấn trực tuyến 30 phút\n\n⭐ **Gói tiêu chuẩn** - 2.500.000đ:\n- Quét và phân tích chuyên sâu\n- Báo cáo chi tiết 50 trang\n- Tư vấn trực tiếp 60 phút\n- Lộ trình phát triển cá nhân\n\n🏆 **Gói VIP** - 4.500.000đ:\n- Toàn bộ dịch vụ gói tiêu chuẩn\n- Tư vấn 2 lần (ban đầu + sau 3 tháng)\n- Hỗ trợ trực tuyến 6 tháng\n- Tư vấn gia đình (tối đa 4 người)\n\n🎁 Giảm 20% cho nhóm từ 3 người trở lên!',

        'đặt lịch': 'Để đặt lịch tư vấn, bạn có thể:\n\n📞 **Hotline**: 0123-456-789 (8:00 - 20:00)\n📧 **Email**: contact@hifive.com\n💬 **Website**: www.hifive.com/booking\n📍 **Địa chỉ**: 123 Đường ABC, Quận Đống Đa, Hà Nội\n\n⏰ **Quy trình đặt lịch**:\n1. Liên hệ qua kênh tiện nhất\n2. Chọn gói dịch vụ và thời gian\n3. Cung cấp thông tin cơ bản\n4. Nhận xác nhận qua SMS/Email\n5. Đến trung tâm đúng giờ hẹn\n\n🎁 Ưu đãi: Đặt lịch online giảm 10%!',

        'bảo mật': 'Cam kết bảo mật thông tin khách hàng:\n\n🔒 **Bảo vệ dữ liệu**:\n- Hệ thống mã hóa chuẩn quốc tế\n- Không chia sẻ thông tin với bên thứ ba\n- Lưu trữ an toàn theo quy định pháp luật\n\n📋 **Quyền riêng tư**:\n- Thông tin chỉ sử dụng cho mục đích tư vấn\n- Khách hàng có quyền yêu cầu xóa dữ liệu\n- Báo cáo chỉ gửi cho khách hàng\n\n✅ **Chứng nhận**:\n- ISO 27001 về bảo mật thông tin\n- Tuân thủ Luật Bảo vệ dữ liệu cá nhân Việt Nam\n\n💼 Bạn hoàn toàn yên tâm về quyền riêng tư!',

        'khác biệt': 'Sự khác biệt của Hi!Five:\n\n🔬 **Công nghệ tiên tiến**:\n- Máy quét vân tay độ phân giải cao nhất\n- Phần mềm phân tích AI hiện đại\n- Cập nhật nghiên cứu quốc tế mới nhất\n\n👨‍🎓 **Đội ngũ chuyên gia**:\n- 50+ chuyên gia có chứng chỉ quốc tế\n- 15 năm kinh nghiệm trung bình\n- Đào tạo liên tục tại nước ngoài\n\n📊 **Báo cáo toàn diện**:\n- 50+ trang phân tích chi tiết\n- Biểu đồ trực quan dễ hiểu\n- Lộ trình cụ thể từng giai đoạn\n\n🤝 **Hỗ trợ lâu dài**:\n- Tư vấn sau phân tích miễn phí\n- Theo dõi tiến độ phát triển\n- Cộng đồng khách hàng sôi động',

        'mặc định': 'Tôi là AI Assistant của Hi!Five, chuyên tư vấn về sinh trắc học vân tay. Tôi có thể giúp bạn:\n\n🔍 Giải thích về sinh trắc học và vân tay\n🎯 Tư vấn định hướng nghề nghiệp\n👶 Tư vấn giáo dục con cái\n💡 Phân tích tính cách và năng lực\n📊 Giải đáp về báo cáo phân tích\n💰 Thông tin về dịch vụ và giá cả\n📅 Hướng dẫn đặt lịch tư vấn\n\nBạn muốn tìm hiểu về vấn đề gì? Hãy đặt câu hỏi cụ thể để tôi có thể hỗ trợ tốt nhất! 😊'
    };

    if (lowerMessage === 'hi' ||
        lowerMessage === 'hello' ||
        lowerMessage.includes('xin chào')) {
        return '👋 Xin chào! Tôi là AI Assistant của Hi!Five. Rất vui được hỗ trợ bạn tìm hiểu về sinh trắc học vân tay. Bạn có câu hỏi gì muốn hỏi tôi không?';
    }

    if (lowerMessage.includes('cảm ơn') || lowerMessage.includes('thanks')) {
        return '🙏 Rất vui được giúp đỡ bạn! Nếu bạn còn thắc mắc gì khác về sinh trắc học vân tay, đừng ngại hỏi nhé. Chúc bạn một ngày tốt lành! ✨';
    }

    for (let key in responses) {
        if (key !== 'mặc định' && lowerMessage.includes(key)) {
            return responses[key];
        }
    }

    return responses['mặc định'];
}

async function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    if (!message && !selectedImageBase64) return;

    // Hiển thị tin nhắn user
    addMessage({
        text: message,
        imageBase64: selectedImageBase64
    }, true);

    input.value = '';
    input.style.height = 'auto';
    document.getElementById('sendBtn').disabled = true;

    showTypingIndicator();

    try {
        // ✅ TRƯỜNG HỢP 1: KHÔNG CÓ ẢNH → dùng AI JS local
        if (!selectedImageBase64) {
            await new Promise(r => setTimeout(r, 600)); // giả lập typing

            const aiText = getAIResponse(message);
            removeTypingIndicator();

            addMessage({ text: aiText }, false);
            return;
        }

        // ✅ TRƯỜNG HỢP 2: CÓ ẢNH → gọi backend
        const response = await fetch('/AIChat/SendMessage', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                message: message,
                imageBase64: selectedImageBase64
            })
        });

        const data = await response.json();
        removeTypingIndicator();

        if (data.success) {
            addMessage({ text: data.message }, false);
        } else {
            addMessage({ text: '⚠️ ' + data.error }, false);
        }
    } catch (err) {
        removeTypingIndicator();
        addMessage({ text: '❌ Không thể kết nối server' }, false);
    } finally {
        selectedImageBase64 = null;
        removeFile();
        document.getElementById('sendBtn').disabled = false;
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

    if (!file.type.startsWith('image/')) {
        alert('Chỉ hỗ trợ ảnh');
        return;
    }

    if (file.size > 4 * 1024 * 1024) {
        alert('Ảnh tối đa 4MB');
        return;
    }

    selectedFile = file;

    document.getElementById('fileName').textContent = file.name;
    document.getElementById('fileSize').textContent =
        (file.size / 1024 / 1024).toFixed(2) + ' MB';

    const reader = new FileReader();
    reader.onload = e => {
        selectedImageBase64 = e.target.result.split(',')[1];

        document.getElementById('previewImage').src = e.target.result;
        document.getElementById('filePreview').classList.add('active');
    };

    reader.readAsDataURL(file);
}

function removeFile() {
    selectedFile = null;
    selectedImageBase64 = null;

    document.getElementById('previewImage').src = '';
    document.getElementById('fileName').textContent = '';
    document.getElementById('fileSize').textContent = '';
    document.getElementById('filePreview').classList.remove('active');

    document.getElementById('fileInput').value = '';
}

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('chatInput').focus();
});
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
    // window.location.href = '/profile.html';
}

// Load conversation
document.querySelectorAll('.conversation-item').forEach(item => {
    item.addEventListener('click', function () {
        // Remove active class from all items
        document.querySelectorAll('.conversation-item').forEach(i => {
            i.classList.remove('active');
        });

        // Add active class to clicked item
        this.classList.add('active');

        // Close sidebar on mobile
        if (window.innerWidth <= 768) {
            toggleSidebar();
        }

        // Here you would load the conversation history
        // For demo, just show an alert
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
    if (window.scrollY > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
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

// Theme Toggle
function toggleTheme() {
    const body = document.body;
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    body.classList.toggle('light-theme');

    if (body.classList.contains('light-theme')) {
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        localStorage.setItem('theme', 'light');
        shapes.forEach((shape, index) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        themeIcon.textContent = '🌙';
        logoImg.src = '/assets/img/logo_chutrang.png';
        localStorage.setItem('theme', 'dark');
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1)';
        });
    }
}

window.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = themeToggle.querySelector('.theme-icon');
    const shapes = document.querySelectorAll('.shape');
    const logoImg = document.getElementById('logoImg');

    // Load theme
    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
        themeIcon.textContent = '☀️';
        logoImg.src = '/assets/img/logo_chuden.png';
        shapes.forEach((shape) => {
            shape.style.filter = 'brightness(1.3)';
        });
    } else {
        // Đảm bảo theme tối hiển thị đúng logo
        logoImg.src = '/assets/img/logo_chutrang.png';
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
function goToSettings() {
    alert('Chuyển đến cài đặt');
}

function goToHistory() {
    alert('Chuyển đến lịch sử tư vấn');
}

function goToAppointments() {
    alert('Chuyển đến lịch hẹn');
}