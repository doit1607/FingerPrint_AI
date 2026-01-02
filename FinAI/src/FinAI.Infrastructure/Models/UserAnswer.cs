using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class UserAnswer
{
    public int AnswerId { get; set; }

    public int SessionId { get; set; }

    public int QuestionId { get; set; }

    public int? SelectedOptionId { get; set; }

    public int? AnswerValue { get; set; }

    public string? AnswerText { get; set; }

    public DateTime AnsweredAt { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual AnswerOption? SelectedOption { get; set; }

    public virtual TestSession Session { get; set; } = null!;
}
