using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class FingerprintSubmission
{
    public Guid SubmissionId { get; set; }

    public Guid UserId { get; set; }

    public string? Status { get; set; }

    public string? SubmissionType { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AnalysisReport> AnalysisReports { get; set; } = new List<AnalysisReport>();

    public virtual ICollection<FingerprintImage> FingerprintImages { get; set; } = new List<FingerprintImage>();

    public virtual User User { get; set; } = null!;
}
