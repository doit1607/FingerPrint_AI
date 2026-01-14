using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Markdig;
using Polly;
using Polly.Retry;

namespace FinAI.WebPortal.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly ILogger<GeminiService> _logger;
        private readonly MarkdownPipeline _markdownPipeline;
        private bool _isApiAvailable = true;
        private readonly AsyncRetryPolicy _retryPolicy;

        public GeminiService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            // ✅ Đọc từ Environment Variable hoặc User Secrets
            _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                      ?? _configuration["Gemini:ApiKey"]
                      ?? throw new ArgumentNullException("Gemini API Key not found");

            _markdownPipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .Build();

            // ✅ Cải thiện retry policy - KHÔNG retry khi lỗi quota/permission
            _retryPolicy = Policy
                .Handle<HttpRequestException>(ex =>
                    !ex.Message.Contains("TooManyRequests") &&
                    !ex.Message.Contains("Forbidden") &&
                    !ex.Message.Contains("RESOURCE_EXHAUSTED"))
                .Or<TaskCanceledException>()
                .WaitAndRetryAsync(
                    retryCount: 2, // Giảm từ 3 xuống 2
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (exception, timeSpan, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            "Retry {RetryCount} after {TotalSeconds}s due to: {ExceptionMessage}",
                            retryCount,
                            timeSpan.TotalSeconds,
                            exception.Message);
                    });
        }

        public async Task<string> GenerateResponseAsync(string userMessage)
        {
            return await GenerateResponseWithImageAsync(userMessage, null);
        }

        public async Task<string> GenerateResponseWithImageAsync(string userMessage, string? base64Image = null)
        {
            if (!_isApiAvailable)
            {
                _logger.LogWarning("API is marked as unavailable, using fallback");
                return GetFallbackResponse(userMessage);
            }

            try
            {
                return await _retryPolicy.ExecuteAsync(async () =>
                {
                    var modelName = "gemini-2.5-flash"; // ✅ Sử dụng model mới hơn
                    var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={_apiKey}";

                    var systemContext = @"Bạn là AI Assistant chuyên nghiệp của Hi!Five - Trung tâm tư vấn sinh trắc học vân tay hàng đầu Việt Nam.

Nhiệm vụ của bạn:
- Tư vấn về sinh trắc học vân tay, phân tích tính cách
- Giải thích các loại vân tay: Vân xoáy (Whorl), Vân tròn (Loop), Vân cung (Arch)
- Định hướng nghề nghiệp dựa trên phân tích vân tay
- Tư vấn giáo dục con cái qua phân tích sinh trắc
- Phân tích ảnh vân tay khi được cung cấp
- Cung cấp thông tin về dịch vụ và giá cả

Thông tin dịch vụ:
- Gói cơ bản: 1.500.000đ (Báo cáo 30 trang, tư vấn online 30 phút)
- Gói tiêu chuẩn: 2.500.000đ (Báo cáo 50 trang, tư vấn trực tiếp 60 phút)
- Gói VIP: 4.500.000đ (Tư vấn 2 lần, hỗ trợ 6 tháng, tư vấn gia đình)

Liên hệ:
- Hotline: 0123-456-789
- Email: contact@hifive.com
- Địa chỉ: 123 Đường ABC, Quận Đống Đa, Hà Nội

Hãy trả lời thân thiện, chuyên nghiệp với định dạng Markdown.";

                    var parts = new List<object>
                    {
                        new { text = systemContext }
                    };

                    if (!string.IsNullOrEmpty(base64Image))
                    {
                        var base64Data = base64Image.Contains(",")
                            ? base64Image.Split(',')[1]
                            : base64Image;

                        var mimeType = DetectImageMimeType(base64Image);

                        parts.Add(new
                        {
                            inline_data = new
                            {
                                mime_type = mimeType,
                                data = base64Data
                            }
                        });
                    }

                    parts.Add(new { text = $"Câu hỏi của khách hàng: {userMessage}" });

                    var requestBody = new
                    {
                        contents = new[]
                        {
                            new { parts = parts.ToArray() }
                        },
                        generationConfig = new
                        {
                            temperature = 0.7,
                            topK = 40,
                            topP = 0.95,
                            maxOutputTokens = 2048,
                        }
                    };

                    var jsonContent = JsonSerializer.Serialize(requestBody);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    var response = await _httpClient.PostAsync(endpoint, content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Gemini API Error: {StatusCode} - {Content}", response.StatusCode, responseContent);

                        // ✅ Xử lý các lỗi đặc biệt - KHÔNG retry
                        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests ||
                            response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
                            responseContent.Contains("RESOURCE_EXHAUSTED") ||
                            responseContent.Contains("quota"))
                        {
                            _isApiAvailable = false;
                            _logger.LogWarning("API quota exceeded or forbidden, switching to fallback mode permanently");
                            return GetFallbackResponse(userMessage);
                        }

                        if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                        {
                            _isApiAvailable = false;
                            _logger.LogWarning("API temporarily unavailable, switching to fallback mode");
                            return GetFallbackResponse(userMessage);
                        }

                        throw new HttpRequestException($"API Error: {response.StatusCode}");
                    }

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                    };

                    var result = JsonSerializer.Deserialize<GeminiResponse>(responseContent, options);
                    var text = result?.Candidates?[0]?.Content?.Parts?[0]?.Text;

                    if (string.IsNullOrWhiteSpace(text))
                    {
                        _logger.LogWarning("Empty response from API, using fallback");
                        return GetFallbackResponse(userMessage);
                    }

                    // Reset availability flag on success
                    _isApiAvailable = true;

                    return FormatMarkdownToHtml(text);
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Gemini API after retries");
                _isApiAvailable = false; // ✅ Đánh dấu API không khả dụng
                return GetFallbackResponse(userMessage);
            }
        }

        public async Task<string> GetWelcomeMessageAsync()
        {
            return FormatMarkdownToHtml(@"## Chào mừng bạn đến với Hi!Five! 🎉

**Hi!Five** – Trung tâm tư vấn sinh trắc học vân tay hàng đầu Việt Nam!

Tôi là AI Assistant chuyên nghiệp từ Hi!Five, rất vui được hỗ trợ bạn. Tôi có thể giúp bạn tìm hiểu về:

• 🔬 **Sinh trắc học vân tay** và phân tích tính cách
• 🌀 **Giải thích các loại vân tay** cơ bản (Vân xoáy, Vân tròn, Vân cung)
• 🎯 **Định hướng nghề nghiệp** phù hợp
• 👶 **Tư vấn giáo dục con cái**
• 📸 **Phân tích sơ bộ vân tay** của bạn (nếu bạn cung cấp ảnh)
• 💎 Và cung cấp thông tin chi tiết về **các gói dịch vụ của Hi!Five**

Bạn đang quan tâm đến điều gì về sinh trắc học vân tay? Hãy cho tôi biết nhé! 😊");
        }

        private string GetFallbackResponse(string userMessage)
        {
            var lowerMessage = userMessage.ToLower();

            // Check for greeting
            if (lowerMessage.Contains("xin chào") ||
                lowerMessage.Contains("hello") ||
                lowerMessage.Contains("hi") ||
                lowerMessage.Contains("chào"))
            {
                return FormatMarkdownToHtml(@"## Chào mừng bạn đến với Hi!Five! 🎉

**Hi!Five** – Trung tâm tư vấn sinh trắc học vân tay hàng đầu Việt Nam!

Tôi là AI Assistant chuyên nghiệp từ Hi!Five, rất vui được hỗ trợ bạn. Tôi có thể giúp bạn tìm hiểu về:

• 🔬 **Sinh trắc học vân tay** và phân tích tính cách
• 🌀 **Giải thích các loại vân tay** cơ bản (Vân xoáy, Vân tròn, Vân cung)
• 🎯 **Định hướng nghề nghiệp** phù hợp
• 👶 **Tư vấn giáo dục con cái**
• 📸 **Phân tích sơ bộ vân tay** của bạn (nếu bạn cung cấp ảnh)
• 💎 Và cung cấp thông tin chi tiết về **các gói dịch vụ của Hi!Five**

Bạn đang quan tâm đến điều gì về sinh trắc học vân tay? Hãy cho tôi biết nhé! 😊");
            }

            var responses = new Dictionary<string, string>
            {
                ["sinh trắc"] = @"## 🔬 Sinh Trắc Học Vân Tay

**Sinh trắc học vân tay** là phương pháp khoa học phân tích các đặc điểm sinh học của con người thông qua:
- Hình dạng vân tay
- Đường vân
- Cấu trúc vân tay

### ✅ Độ tin cậy
- Vân tay hình thành từ tuần thứ 13-19 thai kỳ
- Không thay đổi suốt đời
- Liên quan đến sự phát triển não bộ

💡 Dựa trên nghiên cứu khoa học não bộ, mỗi loại vân tay phản ánh tính cách, năng lực và khuynh hướng nghề nghiệp.",

                ["loại vân"] = @"## 🌀 Ba Loại Vân Tay Chính

### 1. **Vân Xoáy (Whorl)** 🌀
- Tư duy sáng tạo, độc lập
- Thích khám phá, nghiên cứu
- **Nghề phù hợp**: Thiết kế, Nghệ thuật, IT, Nghiên cứu

### 2. **Vân Tròn (Loop)** ➰
- Linh hoạt, giao tiếp tốt
- Thích hợp tác, làm việc nhóm
- **Nghề phù hợp**: Kinh doanh, Marketing, Sales, HR

### 3. **Vân Cung (Arch)** 🎯
- Thực tế, có trách nhiệm
- Làm việc có hệ thống
- **Nghề phù hợp**: Kỹ thuật, Kế toán, Quản lý dự án",

                ["giá"] = @"## 💰 Bảng Giá Dịch Vụ

### 💎 Gói Cơ Bản - 1.500.000đ
- Quét và phân tích vân tay
- Báo cáo cơ bản 30 trang
- Tư vấn trực tuyến 30 phút

### ⭐ Gói Tiêu Chuẩn - 2.500.000đ
- Quét và phân tích chuyên sâu
- Báo cáo chi tiết 50 trang
- Tư vấn trực tiếp 60 phút
- Lộ trình phát triển cá nhân

### 🏆 Gói VIP - 4.500.000đ
- Toàn bộ dịch vụ gói tiêu chuẩn
- Tư vấn 2 lần (ban đầu + sau 3 tháng)
- Hỗ trợ trực tuyến 6 tháng
- Tư vấn gia đình (tối đa 4 người)

🎁 **Ưu đãi**: Giảm 20% cho nhóm từ 3 người!",

                ["liên hệ"] = @"## 📞 Thông Tin Liên Hệ

- **Hotline**: 0123-456-789 (8:00 - 20:00)
- **Email**: contact@hifive.com
- **Website**: www.hifive.com
- **Địa chỉ**: 123 Đường ABC, Quận Đống Đa, Hà Nội

### ⏰ Giờ làm việc
Thứ 2 - Chủ Nhật: 8:00 - 20:00

🎁 Đặt lịch online giảm 10%!"
            };

            foreach (var kvp in responses)
            {
                if (lowerMessage.Contains(kvp.Key))
                {
                    return FormatMarkdownToHtml(kvp.Value);
                }
            }

            var defaultResponse = @"## 👋 Xin chào! Tôi là AI Assistant của Hi!Five

⚠️ *Hiện tại hệ thống AI đang bận hoặc đạt giới hạn, tôi đang sử dụng chế độ tự động trả lời*

Tôi có thể giúp bạn tìm hiểu về:

🔍 **Sinh trắc học vân tay** - Giải thích cơ bản
🌀 **Loại vân tay** - 3 loại chính và ý nghĩa
🎯 **Định hướng nghề nghiệp** - Tư vấn dựa trên vân tay
💰 **Giá dịch vụ** - Bảng giá chi tiết
📞 **Liên hệ** - Thông tin liên lạc

Bạn muốn tìm hiểu về vấn đề nào? 😊";

            return FormatMarkdownToHtml(defaultResponse);
        }

        private string DetectImageMimeType(string base64String)
        {
            if (base64String.StartsWith("data:"))
            {
                return base64String.Split(';')[0].Replace("data:", "");
            }
            return "image/jpeg";
        }

        private string FormatMarkdownToHtml(string markdownText)
        {
            try
            {
                var html = Markdown.ToHtml(markdownText, _markdownPipeline);
                return EnhanceHtmlFormatting(html);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error formatting markdown");
                return $"<p>{System.Net.WebUtility.HtmlEncode(markdownText)}</p>";
            }
        }

        private string EnhanceHtmlFormatting(string html)
        {
            html = html.Replace("<ul>", "<ul class='ai-list'>");
            html = html.Replace("<ol>", "<ol class='ai-list-ordered'>");
            html = html.Replace("<li>", "<li class='ai-list-item'>");
            html = html.Replace("<p>", "<p class='ai-paragraph'>");
            html = html.Replace("<h1>", "<h1 class='ai-heading-1'>");
            html = html.Replace("<h2>", "<h2 class='ai-heading-2'>");
            html = html.Replace("<h3>", "<h3 class='ai-heading-3'>");
            html = html.Replace("<strong>", "<strong class='ai-strong'>");
            html = html.Replace("<em>", "<em class='ai-emphasis'>");
            html = html.Replace("<code>", "<code class='ai-code'>");
            html = html.Replace("<pre>", "<pre class='ai-code-block'>");
            html = html.Replace("<blockquote>", "<blockquote class='ai-quote'>");
            return html;
        }

        private string FormatErrorMessage(string message)
        {
            return $"<div class='ai-error-message'>⚠️ {System.Net.WebUtility.HtmlEncode(message)}</div>";
        }
    }

    // Response models
    public class GeminiResponse
    {
        [JsonPropertyName("candidates")]
        public List<Candidate>? Candidates { get; set; }
    }

    public class Candidate
    {
        [JsonPropertyName("content")]
        public Content? Content { get; set; }
    }

    public class Content
    {
        [JsonPropertyName("parts")]
        public List<Part>? Parts { get; set; }
    }

    public class Part
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}