using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Varkstyle
{
    public Guid StyleId { get; set; }

    public string StyleCode { get; set; } = null!;

    public string StyleName { get; set; } = null!;

    public string? Description { get; set; }

    public string? LearningTips { get; set; }

    public string? Weaknesses { get; set; }

    public string? Tools { get; set; }

    public string? Advice { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
