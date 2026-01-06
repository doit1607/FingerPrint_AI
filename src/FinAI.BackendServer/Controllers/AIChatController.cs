using FinAI.BackendServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.BackendServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIChatController : ControllerBase
    {
        private readonly GeminiService _geminiService;
        private readonly ILogger<AIChatController> _logger;

        public AIChatController(GeminiService geminiService, ILogger<AIChatController> logger)
        {
            _geminiService = geminiService;
            _logger = logger;
        }

        /// <summary>
        /// Send a text message to AI
        /// </summary>
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new { success = false, error = "Message cannot be empty" });
                }

                _logger.LogInformation("Received message: {Message}", request.Message);

                var response = await _geminiService.GenerateResponseAsync(request.Message);

                return Ok(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                return StatusCode(500, new { success = false, error = "Internal server error" });
            }
        }

        /// <summary>
        /// Send a message with image to AI
        /// </summary>
        [HttpPost("send-with-image")]
        public async Task<IActionResult> SendMessageWithImage([FromBody] ChatRequestWithImage request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new { success = false, error = "Message cannot be empty" });
                }

                _logger.LogInformation("Received message with image");

                var response = await _geminiService.GenerateResponseWithImageAsync(
                    request.Message, 
                    request.ImageBase64);

                return Ok(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message with image");
                return StatusCode(500, new { success = false, error = "Internal server error" });
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Get the welcome message from AI
        /// </summary>
        [HttpGet("welcome")]
        public async Task<IActionResult> GetWelcome()
        {
            var message = await _geminiService.GetWelcomeMessageAsync();
            return Ok(new { success = true, message });
        }
    }

    // Request models
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class ChatRequestWithImage : ChatRequest
    {
        public string? ImageBase64 { get; set; }
    }
}