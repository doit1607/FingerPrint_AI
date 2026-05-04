using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Message
{
    public Guid MessageId { get; set; }

    public Guid? SenderId { get; set; }

    public string? SenderName { get; set; }

    public string? GuestSessionId { get; set; }

    public Guid? ReceiverId { get; set; }

    public string Content { get; set; } = null!;

    public string? AttachmentUrl { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? Receiver { get; set; }

    public virtual User? Sender { get; set; }
}
