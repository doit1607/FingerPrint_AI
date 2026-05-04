using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class TestSession
{
    public Guid SessionId { get; set; }

    public Guid UserId { get; set; }

    public Guid TestId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public bool IsCompleted { get; set; }

    public int? TotalScore { get; set; }

    public string? ResultJson { get; set; }

    public string? ResultTypeCode { get; set; }

    public virtual ICollection<AnalysisReport> AnalysisReports { get; set; } = new List<AnalysisReport>();

    public virtual Test Test { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
