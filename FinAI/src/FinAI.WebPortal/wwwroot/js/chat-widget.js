// Chat Functions
function toggleChat() {
    const chatBox = document.getElementById('chatBox');
    const chatToggle = document.getElementById('chatToggle');
    const chatBadge = document.getElementById('chatBadge');

    chatBox.classList.toggle('active');
    chatToggle.classList.toggle('active');

    if (chatBox.classList.contains('active')) {
        chatBadge.style.display = 'none';
        document.getElementById('chatInput').focus();
    }
}

function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    if (message) {
        addMessage(message, 'sent');
        input.value = '';

        // Simulate response after 1-2 seconds
        setTimeout(() => {
            autoReply(message);
        }, 1000 + Math.random() * 1000);
    }
}

function handleChatKeyPress(event) {
    if (event.key === 'Enter') {
        sendMessage();
    }
}

function addMessage(text, type = 'received') {
    const messagesContainer = document.getElementById('chatMessages');
    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${type}`;

    const now = new Date();
    const timeStr = now.getHours() + ':' + (now.getMinutes() < 10 ? '0' : '') + now.getMinutes();

    messageDiv.innerHTML = `
    <div class="message-content">
        <p>${text}</p>
        <span class="message-time">${timeStr}</span>
    </div>
    `;

    messagesContainer.appendChild(messageDiv);
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

function sendQuickReply(text) {
    addMessage(text, 'sent');

    setTimeout(() => {
        autoReply(text);
    }, 1000);
}

function autoReply(userMessage) {
    const lowerMessage = userMessage.toLowerCase();
    let reply = '';

    if (lowerMessage.includes('dịch vụ') || lowerMessage.includes('phân tích')) {
        reply = 'Chúng tôi cung cấp dịch vụ phân tích sinh trắc học vân tay với độ chính xác 98%. Bạn sẽ nhận được:\n\n✅ Báo cáo 50+ trang\n✅ Tư vấn trực tiếp với chuyên gia\n✅ Lộ trình phát triển cá nhân\n\nBạn muốn biết thêm chi tiết nào?';
    } else if (lowerMessage.includes('giá') || lowerMessage.includes('phí')) {
        reply = '💰 Bảng giá dịch vụ:\n\n📌 Gói Cơ Bản: 1.500.000đ\n📌 Gói Nâng Cao: 2.500.000đ\n📌 Gói VIP: 3.500.000đ\n\n🎁 Giảm 20% cho nhóm từ 3 người!\n\nBạn có muốn đăng ký tư vấn miễn phí không?';
    } else if (lowerMessage.includes('đặt lịch') || lowerMessage.includes('hẹn')) {
        reply = '📅 Tuyệt vời! Để đặt lịch hẹn, vui lòng:\n\n1️⃣ Gọi hotline: 0123-456-789\n2️⃣ Hoặc để lại thông tin:\n   - Họ tên\n   - Số điện thoại\n   - Thời gian mong muốn\n\nChúng tôi sẽ liên hệ lại trong 24h!';
    } else if (lowerMessage.includes('hotline') || lowerMessage.includes('liên hệ') || lowerMessage.includes('điện thoại')) {
        reply = '📞 Thông tin liên hệ:\n\n☎️ Hotline: 0123-456-789\n📧 Email: contact@sinhtracvantay.com\n📍 Địa chỉ: 123 Đường ABC, Hà Nội\n⏰ Giờ làm việc: 8:00 - 20:00 (Hàng ngày)';
    } else {
        reply = 'Cảm ơn bạn đã liên hệ! Tôi đã ghi nhận câu hỏi của bạn. Đội ngũ tư vấn sẽ phản hồi chi tiết trong vài phút. Hoặc bạn có thể gọi hotline: 0123-456-789 để được hỗ trợ ngay! 😊';
    }

    addMessage(reply, 'received');
}

// Show notification badge on page load
window.addEventListener('load', () => {
    const chatBadge = document.getElementById('chatBadge');
    chatBadge.style.display = 'flex';
});
