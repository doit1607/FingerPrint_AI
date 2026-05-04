using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Service
{
    public Guid ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string ServiceSlug { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    public int? DurationDay { get; set; }

    public string? ServiceType { get; set; }

    public string Currency { get; set; } = null!;

    public string? Features { get; set; }

    public bool IsPopular { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
}
