using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Test
{
    public Guid TestId { get; set; }

    public Guid CategoryId { get; set; }

    public string TestName { get; set; } = null!;

    public string TestSlug { get; set; } = null!;

    public string? Description { get; set; }

    public string? Instructions { get; set; }

    public int? DurationMinutes { get; set; }

    public int TotalQuestions { get; set; }

    public int? PassingScore { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual TestCategory Category { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<TestSession> TestSessions { get; set; } = new List<TestSession>();
}
