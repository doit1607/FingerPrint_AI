using System.ComponentModel.DataAnnotations;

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
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserAvatar { get; set; } = "/images/default-avatar.png";
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public List<MessageDto> Messages { get; set; } = new();
        public string? GuestSessionId { get; set; }
        public bool IsGuest => !string.IsNullOrEmpty(GuestSessionId);
    }


    public class MessageDto
    {
        public Guid Id { get; set; }
        public Guid? SenderId { get; set; }  
        public Guid? ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? SenderName { get; set; }
        public string? AttachmentUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? GuestSessionId { get; set; }
    }

    public class SendMessageViewModel
    {
        public Guid ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? GuestName { get; set; }
        public string? GuestSessionId { get; set; }
    }

    public class ReplyViewModel
    {
        [Required(ErrorMessage = "Nội dung tin nhắn không được để trống")]
        public string Content { get; set; } = string.Empty;
        public Guid? ReceiverUserId { get; set; }
        public string? GuestSessionId { get; set; }
    }
    public class DeleteConversationRequest
    {
        public string Type { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
    }
}