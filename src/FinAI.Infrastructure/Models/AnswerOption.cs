using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class AnswerOption
{
    public int OptionId { get; set; }

    public int QuestionId { get; set; }

    public string OptionText { get; set; } = null!;

    public string? OptionValue { get; set; }

    public int PointValue { get; set; }

    public string? ScoreDimension { get; set; }

    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
