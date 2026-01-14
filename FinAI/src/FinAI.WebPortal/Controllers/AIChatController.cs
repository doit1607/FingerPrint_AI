using FinAI.WebPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class AIChatController : Controller
    {
        private readonly ILogger<AIChatController> _logger;
        private readonly GeminiService _geminiService;

        public AIChatController(
            ILogger<AIChatController> logger,
            GeminiService geminiService)
        {
            _logger = logger;
            _geminiService = geminiService;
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

                _logger.LogInformation("Received message: {Message}", request.Message);

                var response = await _geminiService.GenerateResponseAsync(request.Message);

                return Json(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                return Json(new { success = false, error = "Có lỗi xảy ra" });
            }
        }

        // POST: AIChat/SendMessageWithImage
        [HttpPost]
        public async Task<IActionResult> SendMessageWithImage([FromBody] ChatMessageWithImageRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.ImageBase64))
                {
                    return Json(new { success = false, error = "Vui lòng chọn ảnh để gửi" });
                }

                _logger.LogInformation("Received message with image");

                var messageText = string.IsNullOrWhiteSpace(request.Message) 
                    ? "Hãy phân tích hình ảnh này và cho tôi biết bạn nhìn thấy gì?"
                    : request.Message;

                var response = await _geminiService.GenerateResponseWithImageAsync(
                    messageText,
                    request.ImageBase64);

                return Json(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message with image");
                return Json(new { success = false, error = "Có lỗi xảy ra khi gửi ảnh" });
            }
        }

        // ✅ Thêm API endpoints cho tương thích (nếu cần gọi từ frontend khác)
        [HttpPost("api/aichat/send")]
        public async Task<IActionResult> SendMessageApi([FromBody] ApiChatRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new { success = false, error = "Message cannot be empty" });
                }

                _logger.LogInformation("API: Received message: {Message}", request.Message);

                var response = await _geminiService.GenerateResponseAsync(request.Message);

                return Ok(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error processing message");
                return StatusCode(500, new { success = false, error = "Internal server error" });
            }
        }

        [HttpPost("api/aichat/send-with-image")]
        public async Task<IActionResult> SendMessageWithImageApi([FromBody] ApiChatRequestWithImage request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new { success = false, error = "Message cannot be empty" });
                }

                _logger.LogInformation("API: Received message with image");

                var response = await _geminiService.GenerateResponseWithImageAsync(
                    request.Message,
                    request.ImageBase64);

                return Ok(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error processing message with image");
                return StatusCode(500, new { success = false, error = "Internal server error" });
            }
        }

        [HttpGet("api/aichat/health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }

        [HttpGet("api/aichat/welcome")]
        public async Task<IActionResult> GetWelcome()
        {
            var message = await _geminiService.GetWelcomeMessageAsync();
            return Ok(new { success = true, message });
        }
    }

    // Request models for MVC
    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class ChatMessageWithImageRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
    }

    // Request models for API
    public class ApiChatRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class ApiChatRequestWithImage : ApiChatRequest
    {
        public string? ImageBase64 { get; set; }
    }
}
