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

async function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    if (message) {
        const conversationId = Number(window.currentUserId || 0);
        const senderId = Number(window.currentUserId || 0);
        const senderName = window.currentUserName || "Khách";

        addMessage(message, 'sent');
        input.value = '';
        scrollToBottom();

        // Gửi qua SignalR (real-time)
        const userId = Number(window.currentUserId || 0);
        chatWidgetConnection.invoke("SendMessage", userId, senderId, senderName, message);

        // Gọi API để lưu vào database
        try {
            await fetch('/Chat/SendMessage', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    ConversationId: conversationId,
                    Content: message
                })
            });
        } catch (err) {
        }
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
        <p>${escapeHtml(text)}</p>
        <span class="message-time">${timeStr}</span>
    </div>
    `;

    messagesContainer.appendChild(messageDiv);
    scrollToBottom();
}

function scrollToBottom() {
    const messagesContainer = document.getElementById('chatMessages');
    if (messagesContainer) {
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    }
}

// Escape HTML để tránh XSS
function escapeHtml(text) {
    if (!text) return '';
    return text.replace(/[&<>"']/g, function (c) {
        return ({
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;'
        })[c];
    });
}

// Show notification badge on page load
window.addEventListener('load', () => {
    const chatBadge = document.getElementById('chatBadge');
    chatBadge.style.display = 'flex';
});

// Kết nối SignalR (dùng tên biến riêng để tránh trùng với các trang khác)
const chatWidgetConnection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

// Đảm bảo luôn có currentUserId
if (!window.currentUserId) {
    window.currentUserId = localStorage.getItem('chatGuestId');
    if (!window.currentUserId) {
        window.currentUserId = Date.now();
        localStorage.setItem('chatGuestId', window.currentUserId);
    }
    window.currentUserName = "Khách";
}

// Khi nhận tin nhắn qua SignalR
chatWidgetConnection.on("ReceiveMessage", (senderId, senderName, message) => {
    if (String(senderId) === String(window.currentUserId)) return;
    addMessage(`${senderName}: ${message}`, 'received');
    scrollToBottom();
});

chatWidgetConnection.start().then(() => {
    // Tham gia group hội thoại
    const userId = Number(window.currentUserId || 0);
    chatWidgetConnection.invoke("JoinUserGroup", userId);
});
