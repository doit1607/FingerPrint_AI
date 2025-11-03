using Microsoft.AspNetCore.Mvc;
using WebEXE.Models;
using WebEXE.Services;

namespace WebEXE.Controllers
{
    public class AIChatController : Controller
    {
        private readonly GeminiService _geminiService;

        public AIChatController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new ChatResponse
                    {
                        Success = false,
                        Error = "Tin nhắn không được để trống"
                    });
                }

                // Call Gemini service with or without image
                var response = await _geminiService.GenerateResponseWithImageAsync(
                    request.Message, 
                    request.ImageBase64
                );

                return Ok(new ChatResponse
                {
                    Success = true,
                    Message = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ChatResponse
                {
                    Success = false,
                    Error = ex.Message
                });
            }
        }
    }
}