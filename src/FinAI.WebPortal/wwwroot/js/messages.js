// ==========================================
// 1. CẤU HÌNH SIGNALR
// ==========================================
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .withAutomaticReconnect()
    .build();

const currentAdminId = document.getElementById('currentAdminId')?.value; 

// messages.js
connection.on("ReceiveMessage", (senderIdOrSessionId, senderName, message) => {
    // 1. Kiểm tra có phải chính Admin gửi không (Code cũ của bạn)
    const adminIdElem = document.getElementById('currentAdminId');
    const myId = adminIdElem ? adminIdElem.value.toLowerCase() : "";
    const incomingId = senderIdOrSessionId ? senderIdOrSessionId.toString().toLowerCase() : "";

    if (incomingId === myId) return;

    const activeItem = document.querySelector('.conversation-item.active');
    if (activeItem) {
        const currentActiveId = activeItem.dataset.id.toLowerCase();

        if (incomingId !== currentActiveId) {
            console.log(`Tin nhắn mới từ ${senderName} (ẩn vì đang chat với người khác)`);
            return;
        }
    }

    // 3. Hiện tin nhắn
    addMessageToChat({
        content: message,
        senderName: senderName,
        sentAt: new Date().toISOString(),
        isSentByAdmin: false,
        senderAvatar: "/assets/img/default-user.jpg"
    });
});

// Khởi động SignalR
connection.start().then(() => {
    console.log("SignalR Connected!");
    joinActiveConversation(); 
}).catch(err => console.error("SignalR Error:", err));
connection.onreconnected(connectionId => {
    console.log('Đã kết nối lại. Đang join lại group...');
    joinActiveConversation();
});


// ==========================================
// 2. XỬ LÝ GỬI TIN NHẮN (Admin -> User/Khách)
// ==========================================
async function sendMessage() {
    const input = document.getElementById('messageInput');
    const message = input.value.trim();
    if (message === '') return;

    // Lấy thông tin hội thoại đang mở
    const activeItem = document.querySelector('.conversation-item.active');
    if (!activeItem) {
        alert("Vui lòng chọn một cuộc hội thoại!");
        return;
    }

    const type = activeItem.dataset.type; // "user" hoặc "guest"
    const targetId = activeItem.dataset.id; // "5" hoặc "guest_xyz"

    // Chuẩn bị payload gửi API
    const payload = {
        Content: message,
        ReceiverUserId: null,
        GuestSessionId: null
    };

    if (type === 'user') {
        payload.ReceiverUserId = targetId;
    } else {
        payload.GuestSessionId = targetId;
    }

    try {
        // 1. Gọi API lưu DB
        const response = await fetch('/Admin/ReplyMessage', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (!response.ok) throw new Error("Gửi thất bại");

        // 2. Gửi SignalR để User bên kia nhận được ngay (Optional - nếu Backend chưa handle)
        // Lưu ý: Tốt nhất là Backend (Admin/ReplyMessage) nên bắn SignalR sau khi lưu DB.

        // 3. Hiển thị tin nhắn lên UI của Admin ngay lập tức
        addMessageToChat({
            content: message,
            sentAt: new Date().toISOString(),
            isSentByAdmin: true
        });

        // Reset input
        input.value = '';
        input.style.height = 'auto';
        scrollToBottom();

    } catch (err) {
        console.error("Lỗi gửi tin:", err);
        alert("Có lỗi xảy ra khi gửi tin nhắn.");
    }
}

// Hàm xóa hội thoại
async function deleteConversation(type, id, btnElement) {
    // 1. Hỏi xác nhận trước khi xóa
    if (!confirm("Bạn có chắc chắn muốn xóa toàn bộ tin nhắn của hội thoại này? Hành động này không thể hoàn tác.")) {
        return;
    }

    try {
        // 2. Gửi request xóa lên Server
        const response = await fetch('/Admin/DeleteConversation', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ type: type, Id: id }) // Lưu ý chữ Id viết hoa/thường khớp với DTO C#
        });

        if (response.ok) {
            // 3. Xóa thành công -> Xóa dòng hội thoại khỏi giao diện ngay lập tức
            const conversationItem = btnElement.closest('.conversation-item');
            if (conversationItem) {
                conversationItem.remove();
            }

            // Nếu đang mở hội thoại bị xóa -> Reset khung chat
            const activeItem = document.querySelector('.conversation-item.active');
            if (!activeItem) { // Nếu vừa xóa cái đang active
                document.getElementById('chatMessages').innerHTML = '';
                document.querySelector('.chat-area').innerHTML = `
                    <div class="empty-chat">
                        <i class="bi bi-chat-dots"></i>
                        <h3>Select a conversation</h3>
                        <p>Hội thoại đã bị xóa.</p>
                    </div>
                `;
            }

            alert("Đã xóa hội thoại thành công.");
        } else {
            alert("Lỗi khi xóa hội thoại. Vui lòng thử lại.");
        }
    } catch (error) {
        console.error("Lỗi:", error);
        alert("Có lỗi xảy ra kết nối server.");
    }
}

function selectConversation(element) {
    document.querySelectorAll('.conversation-item').forEach(el => el.classList.remove('active'));
    element.classList.add('active');

    const type = element.dataset.type;
    const id = element.dataset.id;

    // Cập nhật giao diện Header + User Info
    const userName = element.querySelector('h4')?.textContent;
    const userAvatar = element.querySelector('.conversation-avatar img')?.src;

    // Thay đổi Header
    const headerName = document.querySelector('.chat-header .chat-user-details h3');
    const headerAvatar = document.querySelector('.chat-header .chat-avatar img');
    if (headerName) headerName.textContent = userName;
    if (headerAvatar) headerAvatar.src = userAvatar;

    // Thay đổi Panel Info
    const panelName = document.querySelector('.user-info-panel .user-profile h3');
    const panelAvatar = document.querySelector('.user-info-panel .user-profile img');
    if (panelName) panelName.textContent = userName;
    if (panelAvatar) panelAvatar.src = userAvatar;

    joinActiveConversation();
    loadChatHistory(type, id);
}

function loadChatHistory(type, id) {
    const chatContainer = document.getElementById('chatMessages');
    chatContainer.innerHTML = '<div class="text-center p-3">Đang tải...</div>'; // Loading

    $.ajax({
        url: '/Admin/GetConversationHistory',
        type: 'GET',
        data: { type: type, id: id },
        success: function (response) {
            chatContainer.innerHTML = '';
            chatContainer.innerHTML = response;
            scrollToBottom();
        },
        error: function () {
            chatContainer.innerHTML = '<div class="text-danger">Lỗi tải dữ liệu.</div>';
        }
    });
}

function joinActiveConversation() {
    const activeItem = document.querySelector('.conversation-item.active');
    if (activeItem) {
        const type = activeItem.dataset.type;
        const id = activeItem.dataset.id;

        // Tạo GroupId chuẩn: u_5 hoặc g_guest_xyz
        const groupId = (type === 'guest') ? `g_${id}` : `u_${id}`;

        connection.invoke("JoinConversation", groupId)
            .then(() => console.log("Joined Group:", groupId))
            .catch(err => console.error("Join Group Error:", err));
    }
}

// Render tin nhắn mới vào khung chat
function addMessageToChat(msg) {
    const chatMessages = document.getElementById('chatMessages');
    const messageWrapper = document.createElement('div');
    messageWrapper.className = 'message-wrapper ' + (msg.isSentByAdmin ? 'sent' : 'received');

    let avatarHtml = '';

    // Format giờ
    const timeStr = new Date(msg.sentAt).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });

    messageWrapper.innerHTML = `
        ${avatarHtml}
        <div class="message-content">
            <div class="message-bubble">
                <p>${escapeHtml(msg.content)}</p>
            </div>
            <div class="message-info">
                <span class="message-time">${timeStr}</span>
                ${msg.isSentByAdmin ? '<i class="bi bi-check-all"></i>' : ''}
            </div>
        </div>
    `;

    chatMessages.appendChild(messageWrapper);
    scrollToBottom();
}

// Cuộn xuống cuối khung chat
function scrollToBottom() {
    const chatMessages = document.getElementById('chatMessages');
    if (chatMessages) {
        chatMessages.scrollTop = chatMessages.scrollHeight;
    }
}

// Chống XSS
function escapeHtml(text) {
    if (!text) return "";
    const map = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#039;' };
    return text.replace(/[&<>"']/g, m => map[m]);
}


// ==========================================
// 4. EVENT LISTENERS
// ==========================================

// Sự kiện click nút Gửi
const sendBtn = document.getElementById('sendBtn');
if (sendBtn) {
    sendBtn.addEventListener('click', sendMessage);
}

// Sự kiện nhấn Enter trong ô input
const messageInput = document.getElementById('messageInput');
if (messageInput) {
    // Tự động giãn chiều cao textarea
    messageInput.addEventListener('input', function () {
        this.style.height = 'auto';
        this.style.height = (this.scrollHeight) + 'px';
    });

    // Enter để gửi, Shift+Enter xuống dòng
    messageInput.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    });
}

// Auto scroll khi mới vào trang
window.addEventListener('load', () => {
    scrollToBottom();
});

// Search hội thoại (Client-side simple search)
const searchConversations = document.getElementById('searchConversations');
if (searchConversations) {
    searchConversations.addEventListener('input', function () {
        const searchTerm = this.value.toLowerCase();
        const conversations = document.querySelectorAll('.conversation-item');

        conversations.forEach(conversation => {
            const userName = conversation.querySelector('h4').textContent.toLowerCase();
            const preview = conversation.querySelector('.conversation-preview p').textContent.toLowerCase();

            if (userName.includes(searchTerm) || preview.includes(searchTerm)) {
                conversation.style.display = 'flex';
            } else {
                conversation.style.display = 'none';
            }
        });
    });
}