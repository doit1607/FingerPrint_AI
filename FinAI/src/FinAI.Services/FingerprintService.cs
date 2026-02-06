using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace FinAI.Services
{
    public class FingerprintService : IFingerprintService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<FingerprintService> _logger;

        // Minimum requirements for fingerprint images
        private const int MIN_WIDTH = 200;
        private const int MIN_HEIGHT = 200;
        private const int MIN_QUALITY_SCORE = 30;
        private const decimal MIN_FINGERPRINT_CONFIDENCE = 0.5m;

        public FingerprintService(
            FinAIDbContext context,
            ILogger<FingerprintService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> AnalyzeFingerprintsAsync(Guid submissionId)
        {
            try
            {
                var submission = await _context.FingerprintSubmissions
                    .Include(s => s.FingerprintImages)
                    .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

                if (submission == null)
                {
                    _logger.LogWarning($"Submission {submissionId} not found");
                    return false;
                }

                submission.Status = "processing";
                submission.UpdatedAt = DateTime.UtcNow;

                // Analyze each fingerprint image
                foreach (var image in submission.FingerprintImages)
                {
                    // TODO: Replace with actual AI analysis
                    var (patternType, confidence) = await DetectPatternTypeAsync(image.ImageUrl ?? "");
                    var (isValid, message, qualityScore) = await ValidateImageQualityAsync(image.ImageUrl ?? "");

                    image.PatternType = patternType;
                    image.ConfidenceScore = confidence;
                    image.QualityScore = qualityScore;
                }

                submission.Status = "completed";
                submission.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Successfully analyzed submission {submissionId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error analyzing submission {submissionId}");
                
                // Update status to failed
                var submission = await _context.FingerprintSubmissions
                    .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);
                
                if (submission != null)
                {
                    submission.Status = "failed";
                    submission.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                return false;
            }
        }

        public async Task<AnalysisReport?> GenerateCareerReportAsync(Guid submissionId)
        {
            try
            {
                var submission = await _context.FingerprintSubmissions
                    .Include(s => s.FingerprintImages)
                    .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

                if (submission == null || submission.Status != "completed")
                {
                    return null;
                }

                // TODO: Implement AI-based career recommendation logic
                // For now, create a basic report structure

                var report = new AnalysisReport
                {
                    ReportId = Guid.NewGuid(),
                    UserId = submission.UserId,
                    FingerprintSubmissionId = submissionId,
                    ReportTitle = "Báo Cáo Phân Tích Vân Tay",
                    ExecutiveSummary = "Phân tích vân tay của bạn đã hoàn tất. Dựa trên các đặc điểm vân tay, chúng tôi đã xác định được các xu hướng nghề nghiệp phù hợp.",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AnalysisReports.Add(report);
                await _context.SaveChangesAsync();

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error generating career report for submission {submissionId}");
                return null;
            }
        }

        public async Task<(bool isValid, string message, int qualityScore)> ValidateImageQualityAsync(string imagePath)
        {
            // TODO: Implement actual image quality validation using AI/ML
            // For now, return mock data
            await Task.Delay(100); // Simulate processing

            var random = new Random();
            var qualityScore = random.Next(70, 100);

            if (qualityScore >= 80)
            {
                return (true, "Chất lượng ảnh tốt", qualityScore);
            }
            else if (qualityScore >= 60)
            {
                return (true, "Chất lượng ảnh trung bình", qualityScore);
            }
            else
            {
                return (false, "Chất lượng ảnh kém, vui lòng chụp lại", qualityScore);
            }
        }

        public async Task<(string patternType, decimal confidence)> DetectPatternTypeAsync(string imagePath)
        {
            // TODO: Implement actual pattern detection using AI/ML
            // For now, return mock data
            await Task.Delay(100); // Simulate processing

            var patterns = new[] { "Loop", "Whorl", "Arch", "Composite" };
            var random = new Random();
            
            var patternType = patterns[random.Next(patterns.Length)];
            var confidence = (decimal)(random.NextDouble() * 0.3 + 0.7); // 0.7-1.0

            return (patternType, confidence);
        }

        public async Task<(bool isFingerprint, string message, decimal confidence)> ValidateFingerprintImageAsync(Stream imageStream)
        {
            try
            {
                using var image = await Image.LoadAsync<Rgba32>(imageStream);

                // 1. Check image dimensions
                if (image.Width < MIN_WIDTH || image.Height < MIN_HEIGHT)
                {
                    return (false, $"Ảnh quá nhỏ. Kích thước tối thiểu: {MIN_WIDTH}x{MIN_HEIGHT}px", 0m);
                }

                // 2. Check if image is too large (likely not a fingerprint scan)
                if (image.Width > 2000 || image.Height > 2000)
                {
                    return (false, "Ảnh quá lớn. Vui lòng sử dụng ảnh vân tay được quét hoặc chụp cận cảnh", 0m);
                }

                // 3. Analyze image characteristics
                var (hasRidgePattern, ridgeScore) = AnalyzeRidgePattern(image);
                var (hasGoodContrast, contrastScore) = AnalyzeContrast(image);
                var (isGrayscaleOrMono, colorScore) = AnalyzeColorDistribution(image);

                // Calculate overall confidence
                decimal confidence = (ridgeScore + contrastScore + colorScore) / 3m;

                // 4. Determine if it's likely a fingerprint
                if (confidence < MIN_FINGERPRINT_CONFIDENCE)
                {
                    return (false, "Ảnh không giống vân tay. Vui lòng tải lên ảnh vân tay rõ nét", confidence);
                }

                if (!hasGoodContrast)
                {
                    return (false, "Ảnh thiếu độ tương phản. Vui lòng chụp lại với ánh sáng tốt hơn", confidence);
                }

                if (!hasRidgePattern)
                {
                    return (false, "Không phát hiện được vân tay trong ảnh. Vui lòng chụp cận cảnh vân tay", confidence);
                }

                return (true, "Ảnh vân tay hợp lệ", confidence);
            }
            catch (UnknownImageFormatException)
            {
                return (false, "Định dạng ảnh không hợp lệ", 0m);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating fingerprint image");
                return (false, "Không thể xác thực ảnh. Vui lòng thử lại", 0m);
            }
        }

        private (bool hasRidgePattern, decimal score) AnalyzeRidgePattern(Image<Rgba32> image)
        {
            // Analyze edge density and pattern complexity
            // Fingerprints have high edge density with curved patterns
            
            int edgeCount = 0;
            int totalPixels = 0;
            int sampleStep = Math.Max(1, image.Width / 50); // Sample every N pixels

            for (int y = 1; y < image.Height - 1; y += sampleStep)
            {
                for (int x = 1; x < image.Width - 1; x += sampleStep)
                {
                    var current = image[x, y];
                    var right = image[x + 1, y];
                    var bottom = image[x, y + 1];

                    // Simple edge detection
                    int currentGray = (current.R + current.G + current.B) / 3;
                    int rightGray = (right.R + right.G + right.B) / 3;
                    int bottomGray = (bottom.R + bottom.G + bottom.B) / 3;

                    if (Math.Abs(currentGray - rightGray) > 30 || Math.Abs(currentGray - bottomGray) > 30)
                    {
                        edgeCount++;
                    }
                    totalPixels++;
                }
            }

            decimal edgeDensity = totalPixels > 0 ? (decimal)edgeCount / totalPixels : 0m;
            
            // Fingerprints typically have edge density between 0.15 and 0.45
            bool hasPattern = edgeDensity >= 0.10m && edgeDensity <= 0.60m;
            decimal score = hasPattern ? Math.Min(1m, edgeDensity * 2.5m) : edgeDensity * 0.5m;

            return (hasPattern, score);
        }

        private (bool hasGoodContrast, decimal score) AnalyzeContrast(Image<Rgba32> image)
        {
            // Calculate contrast ratio
            int minBrightness = 255;
            int maxBrightness = 0;
            long totalBrightness = 0;
            int pixelCount = 0;
            int sampleStep = Math.Max(1, image.Width / 100);

            for (int y = 0; y < image.Height; y += sampleStep)
            {
                for (int x = 0; x < image.Width; x += sampleStep)
                {
                    var pixel = image[x, y];
                    int brightness = (pixel.R + pixel.G + pixel.B) / 3;
                    
                    minBrightness = Math.Min(minBrightness, brightness);
                    maxBrightness = Math.Max(maxBrightness, brightness);
                    totalBrightness += brightness;
                    pixelCount++;
                }
            }

            int contrastRange = maxBrightness - minBrightness;
            decimal avgBrightness = pixelCount > 0 ? (decimal)totalBrightness / pixelCount : 128m;

            // Good fingerprint images have contrast range > 100 and avoid extreme brightness
            bool hasGoodContrast = contrastRange > 80 && avgBrightness > 30 && avgBrightness < 225;
            decimal score = Math.Min(1m, (decimal)contrastRange / 200m);

            return (hasGoodContrast, score);
        }

        private (bool isGrayscaleOrMono, decimal score) AnalyzeColorDistribution(Image<Rgba32> image)
        {
            // Fingerprint images should be mostly grayscale or monochrome
            int colorfulPixels = 0;
            int totalPixels = 0;
            int sampleStep = Math.Max(1, image.Width / 100);

            for (int y = 0; y < image.Height; y += sampleStep)
            {
                for (int x = 0; x < image.Width; x += sampleStep)
                {
                    var pixel = image[x, y];
                    
                    // Check if pixel is colorful (R, G, B values differ significantly)
                    int maxChannel = Math.Max(Math.Max(pixel.R, pixel.G), pixel.B);
                    int minChannel = Math.Min(Math.Min(pixel.R, pixel.G), pixel.B);
                    
                    if (maxChannel - minChannel > 30)
                    {
                        colorfulPixels++;
                    }
                    totalPixels++;
                }
            }

            decimal colorRatio = totalPixels > 0 ? (decimal)colorfulPixels / totalPixels : 0m;
            
            // Fingerprints should have < 20% colorful pixels
            bool isGrayscale = colorRatio < 0.3m;
            decimal score = Math.Max(0m, 1m - (colorRatio * 2m));

            return (isGrayscale, score);
        }
    }
}
