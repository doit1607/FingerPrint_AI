using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class MbtiuserAnswer
{
    public int AnswerId { get; set; }

    public int SessionId { get; set; }

    public int QuestionId { get; set; }

    public int OptionId { get; set; }

    public DateTime AnsweredAt { get; set; }

    public virtual MbtianswerOption Option { get; set; } = null!;

    public virtual Mbtiquestion Question { get; set; } = null!;

    public virtual MbtitestSession Session { get; set; } = null!;
}
