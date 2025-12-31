using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class MbtitestSession
{
    public int SessionId { get; set; }

    public int UserId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public bool IsCompleted { get; set; }

    public string? ResultType { get; set; }

    public int? ScoreE { get; set; }

    public int? ScoreI { get; set; }

    public int? ScoreS { get; set; }

    public int? ScoreN { get; set; }

    public int? ScoreT { get; set; }

    public int? ScoreF { get; set; }

    public int? ScoreJ { get; set; }

    public int? ScoreP { get; set; }

    public virtual ICollection<MbtiuserAnswer> MbtiuserAnswers { get; set; } = new List<MbtiuserAnswer>();

    public virtual User User { get; set; } = null!;
}
