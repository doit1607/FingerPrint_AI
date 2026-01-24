const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

connection.on("ReceiveMessage", (senderId, senderName, message) => {
    // Xử lý render tin nhắn với senderId
});

connection.start().then(() => {
    const activeConversationId = document.querySelector('.conversation-item.active')?.dataset.conversationId;
    if (activeConversationId) {
        connection.invoke("JoinConversation", parseInt(activeConversationId));
    }
});

// Gửi tin nhắn
async function sendMessage() {
    const input = document.getElementById('messageInput');
    const message = input.value.trim();
    if (message === '') return;

    const activeConversationId = document.querySelector('.conversation-item.active')?.dataset.conversationId;
    if (!activeConversationId) return;

    // Gửi qua SignalR (real-time)
    // Ví dụ cho admin gửi
    connection.invoke("SendMessage", parseInt(activeConversationId), 0, "Admin", message);

    // Gửi API để lưu DB
    await fetch('/Admin/SendMessage', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            ConversationId: parseInt(activeConversationId),
            Content: message
        })
    });

    // Hiển thị tin nhắn của mình ngay
    addMessageToChat({
        senderId: 0,
        senderName: "Admin",
        senderAvatar: "/images/default-avatar.png",
        content: message,
        sentAt: new Date().toISOString(),
        isSentByAdmin: true
    });

    input.value = '';
    input.style.height = 'auto';
    scrollToBottom();
}

// Hàm render tin nhắn ra UI
function addMessageToChat(msg) {
    const chatMessages = document.getElementById('chatMessages');
    const messageWrapper = document.createElement('div');
    messageWrapper.className = 'message-wrapper ' + (msg.isSentByAdmin ? 'sent' : 'received');

    let avatarHtml = '';
    if (!msg.isSentByAdmin) {
        avatarHtml = `<div class="message-avatar"><img src="${msg.senderAvatar}" alt="${msg.senderName}"></div>`;
    }

    messageWrapper.innerHTML = `
        ${avatarHtml}
        <div class="message-content">
            <div class="message-bubble">
                <p>${escapeHtml(msg.content)}</p>
            </div>
            <div class="message-info">
                <span class="message-time">${formatTime(msg.sentAt)}</span>
                ${msg.isSentByAdmin ? '<i class="bi bi-check-all"></i>' : ''}
            </div>
        </div>
    `;
    chatMessages.appendChild(messageWrapper);
}

// Helper
function formatTime(isoString) {
    const d = new Date(isoString);
    return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
}
function escapeHtml(text) {
    const map = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#039;' };
    return text.replace(/[&<>"']/g, m => map[m]);
}
function scrollToBottom() {
    const chatMessages = document.getElementById('chatMessages');
    if (chatMessages) chatMessages.scrollTop = chatMessages.scrollHeight;
}

// Gửi tin nhắn khi nhấn Enter
const messageInput = document.getElementById('messageInput');
if (messageInput) {
    messageInput.addEventListener('keydown', function(e) {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    });
}
const sendBtn = document.getElementById('sendBtn');
if (sendBtn) sendBtn.addEventListener('click', sendMessage);

// Auto-resize textarea
const messageInput = document.getElementById('messageInput');
if (messageInput) {
    messageInput.addEventListener('input', function() {
        this.style.height = 'auto';
        this.style.height = (this.scrollHeight) + 'px';
    });

    // Send message on Enter (Shift+Enter for new line)
    messageInput.addEventListener('keydown', function(e) {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    });
}

// Send button click
const sendBtn = document.getElementById('sendBtn');
if (sendBtn) {
    sendBtn.addEventListener('click', sendMessage);
}

// Send message function
function sendMessage() {
    const input = document.getElementById('messageInput');
    const message = input.value.trim();
    
    if (message === '') return;
    
    // Create message element
    const chatMessages = document.getElementById('chatMessages');
    const messageWrapper = document.createElement('div');
    messageWrapper.className = 'message-wrapper sent';
    
    const currentTime = new Date().toLocaleTimeString('en-US', { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: false 
    });
    
    messageWrapper.innerHTML = `
        <div class="message-content">
            <div class="message-bubble">
                <p>${escapeHtml(message)}</p>
            </div>
            <div class="message-info">
                <span class="message-time">${currentTime}</span>
                <i class="bi bi-check-all"></i>
            </div>
        </div>
    `;
    
    chatMessages.appendChild(messageWrapper);
    
    // Clear input and reset height
    input.value = '';
    input.style.height = 'auto';
    
    // Scroll to bottom
    scrollToBottom();
    
    // Show typing indicator (simulate response)
    setTimeout(showTypingIndicator, 1000);
    setTimeout(hideTypingIndicatorAndRespond, 3000);
}

// Show typing indicator
function showTypingIndicator() {
    const typingIndicator = document.getElementById('typingIndicator');
    if (typingIndicator) {
        typingIndicator.style.display = 'flex';
        scrollToBottom();
    }
}

// Hide typing indicator and show response
function hideTypingIndicatorAndRespond() {
    const typingIndicator = document.getElementById('typingIndicator');
    if (typingIndicator) {
        typingIndicator.style.display = 'none';
    }
    
    // Simulate automatic response (for demo purposes)
    const responses = [
        "Thank you for your message. I'll get back to you shortly!",
        "I understand. Let me check that for you.",
        "Got it! I'll look into this right away.",
        "Thanks for reaching out. I'm here to help!"
    ];
    
    const randomResponse = responses[Math.floor(Math.random() * responses.length)];
    addReceivedMessage(randomResponse);
}

// Add received message
function addReceivedMessage(message) {
    const chatMessages = document.getElementById('chatMessages');
    const messageWrapper = document.createElement('div');
    messageWrapper.className = 'message-wrapper received';
    
    const currentTime = new Date().toLocaleTimeString('en-US', { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: false 
    });
    
    // Get avatar from active conversation (placeholder)
    const avatarUrl = 'https://via.placeholder.com/36';
    
    messageWrapper.innerHTML = `
        <div class="message-avatar">
            <img src="${avatarUrl}" alt="User">
        </div>
        <div class="message-content">
            <div class="message-bubble">
                <p>${escapeHtml(message)}</p>
            </div>
            <div class="message-info">
                <span class="message-time">${currentTime}</span>
            </div>
        </div>
    `;
    
    chatMessages.appendChild(messageWrapper);
    scrollToBottom();
}

// Escape HTML to prevent XSS
function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, m => map[m]);
}

// Conversation item click
document.querySelectorAll('.conversation-item').forEach(item => {
    item.addEventListener('click', function() {
        // Remove active class from all items
        document.querySelectorAll('.conversation-item').forEach(i => {
            i.classList.remove('active');
        });
        
        // Add active class to clicked item
        this.classList.add('active');
        
        // In a real app, load conversation messages here
        const conversationId = this.dataset.conversationId;
        console.log('Loading conversation:', conversationId);
        
        // Mark as read (remove unread count)
        const unreadCount = this.querySelector('.unread-count');
        if (unreadCount) {
            unreadCount.remove();
        }
    });
});

// Search conversations
const searchConversations = document.getElementById('searchConversations');
if (searchConversations) {
    searchConversations.addEventListener('input', function() {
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

// Emoji button (placeholder for emoji picker)
const emojiBtn = document.querySelector('.emoji-btn');
if (emojiBtn) {
    emojiBtn.addEventListener('click', function() {
        alert('Emoji picker will be implemented here');
    });
}

// Attach button (placeholder for file upload)
const attachBtn = document.querySelector('.attach-btn');
if (attachBtn) {
    attachBtn.addEventListener('click', function() {
        alert('File attachment will be implemented here');
    });
}

// User info panel toggle
const closePanelBtn = document.getElementById('closePanelBtn');
const userInfoPanel = document.getElementById('userInfoPanel');

if (closePanelBtn && userInfoPanel) {
    closePanelBtn.addEventListener('click', function() {
        userInfoPanel.classList.remove('active');
    });
}

// Auto scroll to bottom on page load
window.addEventListener('load', () => {
    scrollToBottom();
});

// Real-time updates simulation (for demo)
// In production, use SignalR or WebSocket
setInterval(() => {
    // Randomly show online/offline status changes
    const indicators = document.querySelectorAll('.online-indicator');
    indicators.forEach(indicator => {
        if (Math.random() > 0.95) {
            indicator.style.opacity = indicator.style.opacity === '0.3' ? '1' : '0.3';
        }
    });
}, 5000);

console.log('Messages page loaded successfully');