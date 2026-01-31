namespace FinAI.ViewModels
{
    public class FingerprintUploadViewModel
    {
        public Guid UserId { get; set; }
        public string SubmissionType { get; set; } = "manual"; // manual, auto
        // IFormFile will be handled directly in Controller, not in ViewModel
    }

    public class FingerprintImageViewModel
    {
        public Guid ImageId { get; set; }
        public string FingerCode { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string? PatternType { get; set; }
        public decimal? ConfidenceScore { get; set; }
        public int? QualityScore { get; set; }
    }

    public class FingerprintSubmissionViewModel
    {
        public Guid SubmissionId { get; set; }
        public Guid UserId { get; set; }
        public string? Status { get; set; }
        public string? SubmissionType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<FingerprintImageViewModel> Images { get; set; } = new();
    }

    public class FingerprintAnalysisResultViewModel
    {
        public Guid SubmissionId { get; set; }
        public string Status { get; set; } = null!;
        public string Message { get; set; } = null!;
        public List<FingerprintImageViewModel>? ProcessedImages { get; set; }
        public string? AnalysisReportUrl { get; set; }
    }
}
