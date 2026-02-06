using FinAI.Infrastructure.Models;

namespace FinAI.Services
{
    public interface IFingerprintService
    {
        /// <summary>
        /// Analyze fingerprint images and update pattern types, confidence scores, and quality scores
        /// </summary>
        Task<bool> AnalyzeFingerprintsAsync(Guid submissionId);

        /// <summary>
        /// Generate career recommendations based on fingerprint analysis
        /// </summary>
        Task<AnalysisReport?> GenerateCareerReportAsync(Guid submissionId);

        /// <summary>
        /// Validate fingerprint image quality and authenticity
        /// </summary>
        Task<(bool isValid, string message, int qualityScore)> ValidateImageQualityAsync(string imagePath);

        /// <summary>
        /// Validate if uploaded file is actually a fingerprint image
        /// </summary>
        Task<(bool isFingerprint, string message, decimal confidence)> ValidateFingerprintImageAsync(Stream imageStream);

        /// <summary>
        /// Get fingerprint pattern type from image
        /// </summary>
        Task<(string patternType, decimal confidence)> DetectPatternTypeAsync(string imagePath);
    }
}
