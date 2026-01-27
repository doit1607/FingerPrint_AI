using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class UserSubscription
{
    public Guid SubscriptionId { get; set; }

    public Guid UserId { get; set; }

    public Guid ServiceId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime SubscribedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public decimal PaidAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public string? PaymentTransactionId { get; set; }

    public bool AutoRenew { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Service Service { get; set; } = null!;

    public virtual ICollection<SubscriptionHistory> SubscriptionHistories { get; set; } = new List<SubscriptionHistory>();

    public virtual User User { get; set; } = null!;
}
