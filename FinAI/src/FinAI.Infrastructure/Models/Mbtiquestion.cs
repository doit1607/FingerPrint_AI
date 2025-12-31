using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Mbtiquestion
{
    public int QuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public string QuestionCategory { get; set; } = null!;

    public string QuestionType { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<MbtianswerOption> MbtianswerOptions { get; set; } = new List<MbtianswerOption>();

    public virtual ICollection<MbtiuserAnswer> MbtiuserAnswers { get; set; } = new List<MbtiuserAnswer>();
}
