using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class AnswerOption
{
    public Guid OptionId { get; set; }

    public Guid QuestionId { get; set; }

    public string OptionText { get; set; } = null!;

    public string? OptionValue { get; set; }

    public int PointValue { get; set; }

    public string? ScoreDimension { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
