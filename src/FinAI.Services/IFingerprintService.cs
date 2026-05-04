using FinAI.Infrastructure.Models;

namespace FinAI.Services
{
    public interface IFingerprintService
    {
    
        Task<bool> AnalyzeFingerprintsAsync(Guid submissionId, string webRootPath);

     
        Task<AnalysisReport?> GenerateCareerReportAsync(Guid submissionId); // ✅ Thêm dấu chấm phẩy

        Task<(bool isValid, string message, int qualityScore)> ValidateImageQualityAsync(string imagePath);

  
        Task<(bool isFingerprint, string message, decimal confidence)> ValidateFingerprintImageAsync(Stream imageStream);

        Task<(string patternType, decimal confidence)> DetectPatternTypeAsync(string imagePath);
        Task<string> GenerateFingerprintAnalysisAsync(FingerprintSubmission submission);
    }
}
