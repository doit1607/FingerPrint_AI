using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class TestSession
{
    public int SessionId { get; set; }

    public int UserId { get; set; }

    public int TestId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public bool IsCompleted { get; set; }

    public int? TotalScore { get; set; }

    public string? ResultJson { get; set; }

    public string? ResultTypeCode { get; set; }

    public virtual Test Test { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
