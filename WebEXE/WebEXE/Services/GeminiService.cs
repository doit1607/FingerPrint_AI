using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Markdig;

namespace WebEXE.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly ILogger<GeminiService> _logger;
        private readonly MarkdownPipeline _markdownPipeline;

        public GeminiService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = _configuration["Gemini:ApiKey"] ?? throw new ArgumentNullException("Gemini API Key not found");

            // Configure Markdown pipeline
            _markdownPipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .Build();
        }

        // Method for text-only messages
        public async Task<string> GenerateResponseAsync(string userMessage)
        {
            return await GenerateResponseWithImageAsync(userMessage, null);
        }

        // Method for messages with image
        public async Task<string> GenerateResponseWithImageAsync(string userMessage, string? base64Image = null)
        {
            try
            {
                // Use gemini-pro-vision if image is provided, otherwise use gemini-pro
                var modelName = string.IsNullOrEmpty(base64Image) ? "gemini-2.5-pro" : "gemini-flash";
                var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={_apiKey}";

                // Enhanced system context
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

HƯỚNG DẪN ĐỊNH DẠNG:
- Sử dụng **text** cho chữ in đậm
- Sử dụng emoji phù hợp (🔬, 💡, 🎯, ⚡, 📊, 💎, ⭐, 🏆, v.v.)
- Sử dụng dấu gạch đầu dòng (-) cho danh sách
- Sử dụng số thứ tự (1., 2., 3.) cho các bước
- Chia nhỏ đoạn văn, không viết dài dòng
- Sử dụng tiêu đề phụ khi cần thiết
- Thêm khoảng trống giữa các phần

Khi phân tích ảnh vân tay:
- Mô tả chi tiết loại vân tay nhìn thấy
- Giải thích ý nghĩa của từng loại vân
- Đưa ra nhận định về tính cách và năng lực
- Đề xuất định hướng nghề nghiệp phù hợp

Hãy trả lời thân thiện, chuyên nghiệp và có cấu trúc rõ ràng.";

                // Build parts array
                var parts = new List<object>
                {
                    new { text = systemContext }
                };

                // Add image if provided
                if (!string.IsNullOrEmpty(base64Image))
                {
                    // Extract base64 data (remove data:image/...;base64, prefix if exists)
                    var base64Data = base64Image.Contains(",")
                        ? base64Image.Split(',')[1]
                        : base64Image;

                    // Detect mime type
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

                // Add user message
                parts.Add(new { text = $"Câu hỏi của khách hàng: {userMessage}" });

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = parts.ToArray()
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        topK = 40,
                        topP = 0.95,
                        maxOutputTokens = 2048,
                    },
                    safetySettings = new[]
                    {
                        new
                        {
                            category = "HARM_CATEGORY_HARASSMENT",
                            threshold = "BLOCK_MEDIUM_AND_ABOVE"
                        },
                        new
                        {
                            category = "HARM_CATEGORY_HATE_SPEECH",
                            threshold = "BLOCK_MEDIUM_AND_ABOVE"
                        },
                        new
                        {
                            category = "HARM_CATEGORY_SEXUALLY_EXPLICIT",
                            threshold = "BLOCK_MEDIUM_AND_ABOVE"
                        },
                        new
                        {
                            category = "HARM_CATEGORY_DANGEROUS_CONTENT",
                            threshold = "BLOCK_MEDIUM_AND_ABOVE"
                        }
                    }
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                _logger.LogInformation("Sending request to Gemini API with model: {Model}", modelName);

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Gemini API Error: {StatusCode} - {Content}", response.StatusCode, responseContent);
                    return FormatErrorMessage($"Lỗi từ API: {response.StatusCode}");
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                var result = JsonSerializer.Deserialize<GeminiResponse>(responseContent, options);

                if (result?.Candidates == null || result.Candidates.Count == 0)
                {
                    return FormatErrorMessage("API không trả về kết quả");
                }

                var text = result.Candidates[0]?.Content?.Parts?[0]?.Text;

                if (string.IsNullOrWhiteSpace(text))
                {
                    return FormatErrorMessage("Không có nội dung trong phản hồi");
                }

                // Convert Markdown to HTML
                return FormatMarkdownToHtml(text);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Gemini API");
                return FormatErrorMessage($"Lỗi: {ex.Message}");
            }
        }

        private string DetectImageMimeType(string base64String)
        {
            if (base64String.StartsWith("data:"))
            {
                var mimeType = base64String.Split(';')[0].Replace("data:", "");
                return mimeType;
            }

            // Default to JPEG if not specified
            return "image/jpeg";
        }

        private string FormatMarkdownToHtml(string markdownText)
        {
            try
            {
                // Convert Markdown to HTML
                var html = Markdown.ToHtml(markdownText, _markdownPipeline);

                // Enhance formatting
                html = EnhanceHtmlFormatting(html);

                return html;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error formatting markdown, returning plain text");
                return $"<p>{System.Net.WebUtility.HtmlEncode(markdownText)}</p>";
            }
        }

        private string EnhanceHtmlFormatting(string html)
        {
            // Add custom CSS classes for better styling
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

        [JsonPropertyName("promptFeedback")]
        public PromptFeedback? PromptFeedback { get; set; }
    }

    public class Candidate
    {
        [JsonPropertyName("content")]
        public Content? Content { get; set; }

        [JsonPropertyName("finishReason")]
        public string? FinishReason { get; set; }

        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("safetyRatings")]
        public List<SafetyRating>? SafetyRatings { get; set; }
    }

    public class Content
    {
        [JsonPropertyName("parts")]
        public List<Part>? Parts { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }
    }

    public class Part
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class SafetyRating
    {
        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("probability")]
        public string? Probability { get; set; }
    }

    public class PromptFeedback
    {
        [JsonPropertyName("safetyRatings")]
        public List<SafetyRating>? SafetyRatings { get; set; }
    }
}