// ==========================================
// 1. CẤU HÌNH SIGNALR
// ==========================================
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .withAutomaticReconnect()
    .build();

// Khi nhận tin nhắn mới từ Server (User hoặc Khách gửi đến)
connection.on("ReceiveMessage", (senderId, senderName, message) => {
    // Chỉ hiển thị nếu tin nhắn không phải do Admin (mình) gửi
    // (Vì tin mình gửi đã được addMessageToChat xử lý ngay lập tức rồi)
    if (senderName !== "Admin Support") {
        addMessageToChat({
            content: message,
            senderName: senderName,
            sentAt: new Date().toISOString(),
            isSentByAdmin: false, // Tin nhận được
            senderAvatar: "/assets/img/default-avatar.png" // Avatar mặc định
        });
        scrollToBottom();
    }
});

// Khởi động SignalR
connection.start().then(() => {
    console.log("SignalR Connected!");
    joinActiveConversation(); // Join ngay khi vào trang nếu có active
}).catch(err => console.error("SignalR Error:", err));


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
        payload.ReceiverUserId = parseInt(targetId);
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


// ==========================================
// 3. CÁC HÀM XỬ LÝ GIAO DIỆN (UI)
// ==========================================

// Hàm Join Group SignalR khi bấm chọn hội thoại
// Hàm này chạy khi bấm vào một dòng trong danh sách hội thoại
function selectConversation(element) {
    // 1. Lấy thông tin ID từ thẻ HTML
    const type = element.dataset.type; // "user" hoặc "guest"
    const id = element.dataset.id;     // "5" hoặc "guest_xyz"

    // 2. Tạo activeId chuẩn theo format mà Controller mong đợi
    // (u_5 hoặc g_guest_xyz)
    let activeId = "";
    if (type === 'guest') {
        activeId = `g_${id}`;
    } else {
        activeId = `u_${id}`;
    }

    // 3. Chuyển hướng trang để Server load lại dữ liệu tin nhắn mới
    // Lưu ý: Thay "Admin" bằng tên Controller thực tế của bạn nếu khác (ví dụ "Message")
    window.location.href = `/Admin/Messages?activeId=${activeId}`;
}

// Hàm join group dựa trên item đang active (chạy khi load trang)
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
    // Nếu là tin nhận được thì hiện avatar
    if (!msg.isSentByAdmin) {
        avatarHtml = `<div class="message-avatar"><img src="${msg.senderAvatar}" alt="${msg.senderName}"></div>`;
    }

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