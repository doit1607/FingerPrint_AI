using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class SubscriptionHistory
{
    public Guid HistoryId { get; set; }

    public Guid SubscriptionId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldStatus { get; set; }

    public string? NewStatus { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? PerformedByUserId { get; set; }

    public virtual User? PerformedByUser { get; set; }

    public virtual UserSubscription Subscription { get; set; } = null!;
}
