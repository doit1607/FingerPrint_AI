using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class AnalysisReport
{
    public Guid ReportId { get; set; }

    public Guid UserId { get; set; }

    public Guid? TestSessionId { get; set; }

    public Guid? FingerprintSubmissionId { get; set; }

    public string? ReportTitle { get; set; }

    public string? ExecutiveSummary { get; set; }

    public string? PersonalityAnalysis { get; set; }

    public string? StrengthWeaknessAnalysis { get; set; }

    public string? DevelopmentAdvice { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual FingerprintSubmission? FingerprintSubmission { get; set; }

    public virtual ICollection<ReportCareerRecommendation> ReportCareerRecommendations { get; set; } = new List<ReportCareerRecommendation>();

    public virtual TestSession? TestSession { get; set; }

    public virtual User User { get; set; } = null!;
}
