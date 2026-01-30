using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinAI.Services;
using FinAI.ViewModels;
using Markdig;
using Polly;
using Polly.Retry;

namespace FinAI.WebPortal.Services
{
    public class GeminiService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _modelId;

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"];
            _modelId = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
        }
        public async Task<string> GenerateAnalysisAsync(TestResultViewModel result)
        {
            // 1. Chuẩn bị URL API
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelId}:generateContent?key={_apiKey}";

            // 2. Tạo Prompt (câu lệnh nhắc)
            var promptText = BuildPrompt(result);

            // 3. Tạo body request theo chuẩn của Gemini
            var requestBody = new GeminiRequest
            {
                contents = new List<GeminiContent>
                {
                    new GeminiContent
                    {
                        role = "user",
                        parts = new List<GeminiPart>
                        {
                            new GeminiPart { text = promptText }
                        }
                    }
                }
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            try
            {
                // 4. Gửi Request
                var response = await _httpClient.PostAsync(url, jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Gemini API Error: {response.StatusCode} - {error}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var geminiData = JsonSerializer.Deserialize<GeminiResponse>(jsonResponse);

                var text = geminiData?.candidates?.FirstOrDefault()?.content?.parts?.FirstOrDefault()?.text;

                return text ?? "Không thể tạo phân tích lúc này.";
            }
            catch (Exception ex)
            {
                // Log error here
                return $"Lỗi hệ thống AI: {ex.Message}";
            }
        }

        private string BuildPrompt(TestResultViewModel result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Đóng vai chuyên gia tư vấn hướng nghiệp và tâm lý học.");
            sb.AppendLine($"Hãy phân tích kết quả bài test '{result.TestName}' cho người dùng.");
            sb.AppendLine($"Mã kết quả: {result.ResultTypeCode}");
            sb.AppendLine($"Tóm tắt: {result.ResultSummary}");

            sb.AppendLine("Điểm chi tiết các thành phần:");
            if (result.DimensionScores != null)
            {
                foreach (var score in result.DimensionScores)
                {
                    sb.AppendLine($"- {score.Key}: {score.Value}");
                }
            }

            sb.AppendLine("\n--- YÊU CẦU ---");
            sb.AppendLine("Viết một đoạn phân tích ngắn gọn (khoảng 200 từ), giọng văn thân thiện, khích lệ, sử dụng định dạng Markdown.");

            // Tùy biến prompt theo loại bài test
            if (result.CategoryCode == "HOLLAND" || result.CategoryCode == "CAREER")
            {
                sb.AppendLine("1. Giải thích ý nghĩa của mã Holland (RIASEC) này.");
                sb.AppendLine("2. Gợi ý 3 nhóm ngành nghề cụ thể phù hợp nhất tại Việt Nam.");
                sb.AppendLine("3. Một lời khuyên để phát triển sự nghiệp.");
            }
            else if (result.CategoryCode == "VARK")
            {
                sb.AppendLine("1. Nhận xét về phong cách học tập này.");
                sb.AppendLine("2. Đưa ra 3 mẹo học tập cụ thể giúp nhớ lâu hơn.");
            }
            else // MBTI hoặc khác
            {
                sb.AppendLine("1. Điểm mạnh nổi bật nhất của tính cách này.");
                sb.AppendLine("2. Điểm cần khắc phục.");
                sb.AppendLine("3. Lời khuyên phát triển bản thân.");
            }

            return sb.ToString();
        }
    }
}