using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class MbtianswerOption
{
    public int OptionId { get; set; }

    public int QuestionId { get; set; }

    public string OptionText { get; set; } = null!;

    public string OptionValue { get; set; } = null!;

    public int ScoreValue { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<MbtiuserAnswer> MbtiuserAnswers { get; set; } = new List<MbtiuserAnswer>();

    public virtual Mbtiquestion Question { get; set; } = null!;
}
