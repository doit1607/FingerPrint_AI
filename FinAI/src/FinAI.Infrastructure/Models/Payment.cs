using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Payment
{
    public Guid PaymentId { get; set; }

    public Guid UserId { get; set; }

    public Guid? SubscriptionId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? TransactionId { get; set; }

    public string? PaymentGateway { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? FailureReason { get; set; }

    public string? Notes { get; set; }

    public virtual UserSubscription? Subscription { get; set; }

    public virtual User User { get; set; } = null!;
}
