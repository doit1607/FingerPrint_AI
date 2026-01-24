namespace FinAI.ViewModels
{
    public class MessageViewModel
    {
        public List<ConversationDto> Conversations { get; set; } = new();
        public ConversationDto? ActiveConversation { get; set; }
        public int UnreadCount { get; set; }
    }

    public class ConversationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserAvatar { get; set; } = "/images/default-avatar.png";
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public List<MessageDto> Messages { get; set; } = new();
    }

    public class MessageDto
    {
        public int Id { get; set; } // Map từ MessageId
        public int SenderId { get; set; }
        public int? ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? AttachmentUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SendMessageViewModel
    {
        public long ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}