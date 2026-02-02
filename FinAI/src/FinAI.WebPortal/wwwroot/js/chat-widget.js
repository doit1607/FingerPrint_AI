// Biến cờ để kiểm tra đã load tin nhắn chưa
let isMessageLoaded = false;

// Hàm lấy Session ID (Duy nhất cho mỗi trình duyệt khách)
function getChatSessionId() {
    let sessionId = localStorage.getItem('chatSessionId');
    if (!sessionId) {
        sessionId = 'guest_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
        localStorage.setItem('chatSessionId', sessionId);
    }
    return sessionId;
}

async function toggleChat() {
    const chatBox = document.getElementById('chatBox');
    const chatToggle = document.getElementById('chatToggle');
    const chatBadge = document.getElementById('chatBadge');

    chatBox.classList.toggle('active');
    chatToggle.classList.toggle('active');

    if (chatBox.classList.contains('active')) {
        chatBadge.style.display = 'none';
        document.getElementById('chatInput').focus();

        if (!isMessageLoaded) {
            await loadMessages();
            isMessageLoaded = true;
        }
        scrollToBottom();
    }
}

async function loadMessages() {
    try {
        const sessionId = getChatSessionId();
        const response = await fetch(`/Chat/GetHistory?guestSessionId=${sessionId}`);

        if (!response.ok) return;

        const text = await response.text();
        if (!text) return;

        const result = JSON.parse(text);

        // ... bên trong hàm loadMessages ...

        if (result.success && result.data) {
            const currentUserId = window.currentUserId; // ID từ server (nếu đã login)
            const currentSessionId = getChatSessionId(); // ID khách

            result.data.forEach(msg => {
                let type = 'received'; // Mặc định là tin nhận (bên trái - Admin gửi)

                // ======================================================
                // LOGIC PHÂN BIỆT TRÁI/PHẢI (ĐÃ SỬA)
                // ======================================================

                // TRƯỜNG HỢP 1: ĐANG LÀ USER ĐĂNG NHẬP
                if (currentUserId) {
                    // Nếu SenderId trùng với ID mình -> Bên phải
                    if (msg.senderId == currentUserId) {
                        type = 'sent';
                    }
                }
                // TRƯỜNG HỢP 2: ĐANG LÀ KHÁCH VÃNG LAI
                else {
                    // Kiểm tra xem tin nhắn có thuộc Session của mình không
                    if (msg.guestSessionId === currentSessionId) {
                        // QUAN TRỌNG:
                        // - Nếu senderId là NULL -> Là Khách gửi -> Bên phải ('sent')
                        // - Nếu senderId CÓ SỐ (VD: 1) -> Là Admin gửi vào Session này -> Bên trái ('received')
                        if (msg.senderId === null) {
                            type = 'sent';
                        }
                    }
                }

                // Format thời gian
                const date = new Date(msg.createdAt);
                const timeStr = date.getHours() + ':' + (date.getMinutes() < 10 ? '0' : '') + date.getMinutes();

                appendMessageToUI(msg.content, type, timeStr);
            });

            scrollToBottom();
        }
    } catch (error) {
        console.error("Lỗi tải tin nhắn:", error);
    }
}

function sendQuickReply(text) {
    document.getElementById('chatInput').value = text;
    sendMessage();
}

function appendMessageToUI(text, type, timeStr) {
    const messagesContainer = document.getElementById('chatMessages');
    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${type}`;

    messageDiv.innerHTML = `
    <div class="message-content">
        <p>${escapeHtml(text)}</p>
        <span class="message-time">${timeStr}</span>
    </div>
    `;
    messagesContainer.appendChild(messageDiv);
}

async function sendMessage() {
    const input = document.getElementById('chatInput');
    const message = input.value.trim();

    if (message) {
        const sessionId = getChatSessionId();
        const senderName = window.currentUserName || "Khách";

        // Hiển thị ngay lên UI
        addMessage(message, 'sent');
        input.value = '';
        scrollToBottom();

        try {
            await fetch('/Chat/SendMessage', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    Content: message,
                    GuestName: senderName,
                    GuestSessionId: sessionId // Gửi ID này đi
                })
            });

            // Gửi SignalR (Optional - Cần Backend Hub hỗ trợ join group string)
            // chatWidgetConnection.invoke(...) 
        } catch (err) { console.error(err); }
    }
}

function handleChatKeyPress(event) {
    if (event.key === 'Enter') {
        sendMessage();
    }
}

function addMessage(text, type = 'received') {
    const now = new Date();
    const timeStr = now.getHours() + ':' + (now.getMinutes() < 10 ? '0' : '') + now.getMinutes();
    appendMessageToUI(text, type, timeStr);
    scrollToBottom();
}

function scrollToBottom() {
    const messagesContainer = document.getElementById('chatMessages');
    if (messagesContainer) {
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    }
}

function escapeHtml(text) {
    if (!text) return '';
    return text.replace(/[&<>"']/g, function (c) {
        return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c];
    });
}

const chatWidgetConnection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

chatWidgetConnection.on("ReceiveMessage", (conversationId, senderName, message) => {
    // conversationId: Server gửi về (là UserID hoặc GuestSessionID)

    // 1. Lấy ID hiện tại của trình duyệt
    const currentUserId = window.currentUserId; // ID nếu đã login
    const currentSessionId = getChatSessionId(); // Session ID nếu là khách

    // Chuẩn hóa về string chữ thường để so sánh
    const incomingId = String(conversationId || "").toLowerCase();

    // 2. LOGIC CHẶN TIN NHẮN CỦA CHÍNH MÌNH (Để không bị lặp 2 lần)

    // Trường hợp A: Đã đăng nhập
    if (currentUserId) {
        if (incomingId === String(currentUserId).toLowerCase()) {
            return; // Của mình gửi -> Bỏ qua
        }
    }
    // Trường hợp B: Khách vãng lai
    else {
        // Nếu ID server gửi về trùng với Session ID trong LocalStorage -> Là mình gửi
        if (incomingId === currentSessionId.toLowerCase()) {
            return; // Của mình gửi -> Bỏ qua
        }
    }
    addMessage(message, 'received');
    scrollToBottom();
});

chatWidgetConnection.start().then(() => {
    let groupId = "";
    if (window.currentUserId) {
        groupId = `u_${window.currentUserId}`;
    } else {
        const sessionId = getChatSessionId();
        groupId = `g_${sessionId}`;
    }

    chatWidgetConnection.invoke("JoinConversation", groupId)
        .catch(err => console.error("Lỗi Join Group:", err));

}).catch(err => console.error("SignalR Error:", err));