using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class ReportCareerRecommendation
{
    public Guid Id { get; set; }

    public Guid ReportId { get; set; }

    public Guid CareerId { get; set; }

    public int? MatchPercentage { get; set; }

    public string? Reasoning { get; set; }

    public virtual Career Career { get; set; } = null!;

    public virtual AnalysisReport Report { get; set; } = null!;
}
