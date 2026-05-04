using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class FingerprintImage
{
    public Guid ImageId { get; set; }

    public Guid SubmissionId { get; set; }

    public string FingerCode { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? PatternType { get; set; }

    public decimal? ConfidenceScore { get; set; }

    public int? QualityScore { get; set; }

    public virtual FingerprintSubmission Submission { get; set; } = null!;
}
