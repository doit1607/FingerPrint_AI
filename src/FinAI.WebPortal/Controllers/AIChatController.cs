using FinAI.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class AIChatController : Controller
    {
        private readonly ILogger<AIChatController> _logger;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly string _backendApiUrl;

        public AIChatController(
            ILogger<AIChatController> logger, 
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
            _backendApiUrl = _configuration["BackendApi:BaseUrl"] 
                ?? "https://localhost:7002"; // Default Backend URL
        }

        // GET: AIChat/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: AIChat/SendMessage
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return Json(new { success = false, error = "Tin nhắn không được để trống" });
                }

                // Call Backend API
                var apiUrl = $"{_backendApiUrl}/api/aichat/send";
                var response = await _httpClient.PostAsJsonAsync(apiUrl, new { message = request.Message });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
                    return Json(result);
                }

                _logger.LogError("Backend API error: {StatusCode}", response.StatusCode);
                return Json(new { success = false, error = "Lỗi kết nối đến server" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling backend API");
                return Json(new { success = false, error = "Có lỗi xảy ra" });
            }
        }

        // POST: AIChat/SendMessageWithImage
        [HttpPost]
        public async Task<IActionResult> SendMessageWithImage([FromBody] ChatMessageWithImageRequest request)
        {
            try
            {
                // ✅ FIXED: Cho phép gửi chỉ ảnh mà không cần text
                if (string.IsNullOrWhiteSpace(request.ImageBase64))
                {
                    return Json(new { success = false, error = "Vui lòng chọn ảnh để gửi" });
                }

                // ✅ Nếu không có message, dùng prompt mặc định
                var messageText = string.IsNullOrWhiteSpace(request.Message) 
                    ? "Hãy phân tích hình ảnh này và cho tôi biết bạn nhìn thấy gì?"
                    : request.Message;

                // Call Backend API with image
                var apiUrl = $"{_backendApiUrl}/api/aichat/send-with-image";
                var response = await _httpClient.PostAsJsonAsync(apiUrl, new 
                { 
                    message = messageText,
                    imageBase64 = request.ImageBase64 
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
                    return Json(result);
                }

                _logger.LogError("Backend API error: {StatusCode}", response.StatusCode);
                return Json(new { success = false, error = "Lỗi kết nối đến server" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling backend API with image");
                return Json(new { success = false, error = "Có lỗi xảy ra khi gửi ảnh" });
            }
        }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class ChatMessageWithImageRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
    }
}
