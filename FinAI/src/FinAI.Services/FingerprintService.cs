using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Net.Http.Headers;

namespace FinAI.Services
{
    public class FingerprintService : IFingerprintService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<FingerprintService> _logger;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        // Minimum requirements for fingerprint images
        private const int MIN_QUALITY_SCORE = 30;
        private const decimal MIN_FINGERPRINT_CONFIDENCE = 0.5m;

        public FingerprintService(
            FinAIDbContext context,
            ILogger<FingerprintService> logger,
            IConfiguration configuration,
            HttpClient httpClient)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<bool> AnalyzeFingerprintsAsync(Guid submissionId, string webRootPath)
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
                // Gọi Gemini AI phân tích từng ảnh
                foreach (var image in submission.FingerprintImages) {
                    var (patternType, confidence, qualityScore) = await RunGeminiAnalysisAsync(image.ImageUrl ?? "", webRootPath);
                    
                    // Cập nhật thông tin phân tích vào FingerprintImages
                    image.PatternType = patternType; // Loop, Whorl, Arch...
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
            // The Pattern and insights will be handled directly in the Gemini prompt during Analyze
            return ("Unknown", 0.8m); 
        }

        public async Task<(bool isFingerprint, string message, decimal confidence)> ValidateFingerprintImageAsync(Stream imageStream)
        {
            try
            {
                byte[] imageBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await imageStream.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }

                string base64Image = Convert.ToBase64String(imageBytes);
                string apiKey = _configuration["Gemini:ApiKey"];

                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogWarning("Gemini API Key is missing in appsettings.json. Proceeding with mockup validation.");
                    return (true, "Bỏ qua xác thực do thiếu API Key", 0.9m);
                }

                string model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";
                string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new
                                {
                                    text = @"Tôi sẽ gửi cho bạn một bức ảnh. Hãy kiểm tra xem đây có phải là ảnh chụp cận cảnh 1 dấu vân tay con người hay không. 
Nếu ĐÓ KHÔNG PHẢI VÂN TAY (là mặt người, phong cảnh, chó, mèo, mờ tịt không thể nhận diện đường vân...), hãy trả về cho tôi chuỗi JSON cố định này: { ""isValid"": false, ""message"": ""Vui lòng tải lên ảnh vân tay rõ nét."" } 
Nếu đó ĐÚNG LÀ VÂN TAY, hãy trả về JSON: { ""isValid"": true, ""message"": ""Ảnh vân tay hợp lệ."" }"
                                },
                                new
                                {
                                    inlineData = new
                                    {
                                        mimeType = "image/jpeg",
                                        data = base64Image
                                    }
                                }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        responseMimeType = "application/json"
                    }
                };

                var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);

                var responseStr = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonObj = JObject.Parse(responseStr);
                    var textResponse = jsonObj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                    if (!string.IsNullOrEmpty(textResponse))
                    {
                        var geminiResult = JsonConvert.DeserializeObject<GeminiValidationResponse>(textResponse);
                        if(geminiResult != null)
                        {
                            return (geminiResult.IsValid, geminiResult.Message, geminiResult.IsValid ? 0.95m : 0.1m);
                        }
                    }
                }
                else
                {
                    _logger.LogError($"Gemini API validation failed: {response.StatusCode} - {responseStr}");
                }
                
                return (false, "Lỗi kết nối tới AI Phân Tích. Vui lòng thử lại sau.", 0m);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating fingerprint image with Gemini");
                return (false, "Không thể xác thực ảnh. Vui lòng thử lại", 0m);
            }
        }
        public async Task<string> GenerateFingerprintAnalysisAsync(FingerprintSubmission submission)
        {
            try
            {
                if (submission == null || submission.FingerprintImages == null || !submission.FingerprintImages.Any())
                {
                    return "Không có dữ liệu vân tay để phân tích.";
                }

                // Build prompt for AI analysis
                var promptBuilder = new StringBuilder();
                promptBuilder.AppendLine("Bạn là chuyên gia phân tích sinh trắc học vân tay với hơn 20 năm kinh nghiệm.");
                promptBuilder.AppendLine("Hãy phân tích kết quả vân tay dưới đây và đưa ra báo cáo chuyên nghiệp, khoa học nhưng dễ hiểu.");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("=== DỮ LIỆU VÂN TAY ===");
                promptBuilder.AppendLine($"Số lượng vân tay đã phân tích: {submission.FingerprintImages.Count}");
                promptBuilder.AppendLine();

                // Group by pattern type
                var patternCounts = submission.FingerprintImages
                    .Where(img => !string.IsNullOrEmpty(img.PatternType))
                    .GroupBy(img => img.PatternType)
                    .Select(g => new { Pattern = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                if (patternCounts.Any())
                {
                    promptBuilder.AppendLine("Phân bố loại vân:");
                    foreach (var pc in patternCounts)
                    {
                        promptBuilder.AppendLine($"  • {pc.Pattern}: {pc.Count} ngón tay");
                    }
                }

                promptBuilder.AppendLine();
                promptBuilder.AppendLine("=== YÊU CẦU PHÂN TÍCH ===");
                promptBuilder.AppendLine("Hãy viết báo cáo theo cấu trúc sau (300-400 từ):");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("### 📋 Tổng quan về kết quả");
                promptBuilder.AppendLine("- Tóm tắt về các loại vân tay đã phân tích");
                promptBuilder.AppendLine("- Ý nghĩa của mỗi loại vân tay (Loop, Whorl, Arch, Composite)");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("### 🎭 Phân tích tính cách dựa trên vân tay");
                promptBuilder.AppendLine("- Dựa trên tỷ lệ các loại vân, phân tích đặc điểm tính cách chủ đạo");
                promptBuilder.AppendLine("- Điểm mạnh về tính cách và năng lực");
                promptBuilder.AppendLine("- Điểm cần phát triển (nêu một cách tích cực)");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("### 💼 Gợi ý nghề nghiệp phù hợp");
                promptBuilder.AppendLine("- 5-7 nghề nghiệp CỤ THỂ phù hợp với đặc điểm vân tay");
                promptBuilder.AppendLine("- Ưu tiên các nghề nghiệp tại Việt Nam");
                promptBuilder.AppendLine("- Giải thích TẠI SAO những nghề này phù hợp");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("### 💡 Lời khuyên phát triển");
                promptBuilder.AppendLine("- 3-4 lời khuyên CỤ THỂ để phát triển sự nghiệp");
                promptBuilder.AppendLine("- Kỹ năng nên học và rèn luyện");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("**Lưu ý quan trọng:**");
                promptBuilder.AppendLine("- Sử dụng giọng văn chuyên nghiệp nhưng thân thiện, khích lệ");
                promptBuilder.AppendLine("- Dùng Markdown để format (**, ###, bullet points)");
                promptBuilder.AppendLine("- Phải CỤ THỂ, THỰC TẾ với thị trường Việt Nam");
                promptBuilder.AppendLine("- Tránh nói chung chung, mỗi câu phải có giá trị thông tin");

                string prompt = promptBuilder.ToString();

                // Call Gemini API
                string apiKey = _configuration["Gemini:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogWarning("Gemini API Key is missing. Returning default analysis.");
                    return GetDefaultAnalysis(submission);
                }

                string model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";
                string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);
                var responseStr = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonObj = JObject.Parse(responseStr);
                    var textResponse = jsonObj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                    if (!string.IsNullOrEmpty(textResponse))
                    {
                        _logger.LogInformation("Successfully generated fingerprint analysis using Gemini AI");
                        return textResponse;
                    }
                }

                _logger.LogError($"Gemini API failed: {response.StatusCode} - {responseStr}");
                return GetDefaultAnalysis(submission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating fingerprint analysis");
                return "Không thể tạo phân tích AI lúc này. Vui lòng thử lại sau.";
            }
        }

        // Helper method to generate default analysis when AI fails
        private string GetDefaultAnalysis(FingerprintSubmission submission)
        {
            var patternCounts = submission.FingerprintImages
                .Where(img => !string.IsNullOrEmpty(img.PatternType))
                .GroupBy(img => img.PatternType)
                .Select(g => new { Pattern = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .First();

            var dominantPattern = patternCounts.Pattern;

            var analysis = new StringBuilder();
            analysis.AppendLine("### 📋 Tổng quan về kết quả");
            analysis.AppendLine($"Hệ thống đã phân tích {submission.FingerprintImages.Count} mẫu vân tay của bạn. ");
            analysis.AppendLine($"Loại vân chủ đạo của bạn là **{dominantPattern}**.");
            analysis.AppendLine();
            analysis.AppendLine("### 🎭 Phân tích tính cách");
            analysis.AppendLine("Dựa trên đặc điểm vân tay, bạn có xu hướng là người có tư duy logic, khả năng phân tích tốt và thích làm việc có hệ thống.");
            analysis.AppendLine();
            analysis.AppendLine("### 💼 Gợi ý nghề nghiệp");
            analysis.AppendLine("Các nghề nghiệp phù hợp: Kỹ sư phần mềm, Phân tích dữ liệu, Kế toán, Quản lý dự án, Nghiên cứu khoa học.");
            analysis.AppendLine();
            analysis.AppendLine("### 💡 Lời khuyên");
            analysis.AppendLine("Hãy tiếp tục phát triển kỹ năng chuyên môn và xây dựng mạng lưới quan hệ để thành công trong sự nghiệp.");

            return analysis.ToString();
        }

        private class GeminiValidationResponse
        {
            [JsonProperty("isValid")]
            public bool IsValid { get; set; }
            [JsonProperty("message")]
            public string Message { get; set; }
        }

        private async Task<(string patternType, decimal confidence, int qualityScore)> RunGeminiAnalysisAsync(string imageUrl, string webRootPath)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl)) return ("Unknown", 0m, 0);

                string physicalPath = Path.Combine(webRootPath, imageUrl.TrimStart('/').Replace('/', '\\'));
                if (!File.Exists(physicalPath)) return ("Unknown", 0m, 0);

                byte[] imageBytes = await File.ReadAllBytesAsync(physicalPath);
                string base64Image = Convert.ToBase64String(imageBytes);

                string apiKey = _configuration["Gemini:ApiKey"];
                if (string.IsNullOrEmpty(apiKey)) return ("Loop", 0.9m, 85);

                string model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";
                string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new
                                {
                                    text = "Phân tích hình ảnh dấu vân tay này. Hãy trả về ĐÚNG MỘT chuỗi JSON với định dạng sau (không chứa dấu backtick): { \"patternType\": \"Loop\" , \"confidenceScore\": 0.92, \"qualityScore\": 85 }. Trong đó patternType là 1 trong 4 loại (Loop, Whorl, Arch, Composite), confidenceScore là hệ số tin cậy (0-1), qualityScore là chất lượng ảnh (0-100)."
                                },
                                new
                                {
                                    inlineData = new
                                    {
                                        mimeType = "image/jpeg",
                                        data = base64Image
                                    }
                                }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        responseMimeType = "application/json"
                    }
                };

                var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);
                var responseStr = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonObj = JObject.Parse(responseStr);
                    var textResponse = jsonObj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                    if (!string.IsNullOrEmpty(textResponse))
                    {
                        var geminiResult = JsonConvert.DeserializeObject<GeminiAnalysisResponse>(textResponse);
                        if (geminiResult != null)
                        {
                            return (geminiResult.PatternType, geminiResult.ConfidenceScore, geminiResult.QualityScore);
                        }
                    }
                }
                
                _logger.LogError($"Gemini Analysis failed: {response.StatusCode} - {responseStr}");
                return ("Unknown", 0m, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running Gemini analysis.");
                return ("Unknown", 0m, 0);
            }
        }

        private class GeminiAnalysisResponse
        {
            [JsonProperty("patternType")]
            public string PatternType { get; set; }
            [JsonProperty("confidenceScore")]
            public decimal ConfidenceScore { get; set; }
            [JsonProperty("qualityScore")]
            public int QualityScore { get; set; }
        }
    }
}
