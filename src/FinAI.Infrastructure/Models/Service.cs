using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string ServiceSlug { get; set; } = null!;

    public string? Description { get; set; }

    public string? IconClass { get; set; }

    public decimal Price { get; set; }

    public string Currency { get; set; } = null!;

    public string? Features { get; set; }

    public bool IsPopular { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
