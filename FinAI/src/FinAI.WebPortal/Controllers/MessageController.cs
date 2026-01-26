using System.Security.Claims;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        [Route("Chat/GetHistory")]
        // Nhận thêm guestSessionId từ URL (Query String)
        public async Task<IActionResult> GetChatHistory([FromQuery] string? guestSessionId)
        {
            int currentUserId = GetCurrentUserId();
            int adminId = 1;

            // Truyền guestSessionId vào service
            var messages = await _messageService.GetConversationHistoryAsync(currentUserId, adminId, guestSessionId);

            return Json(new { success = true, data = messages });
        }

        [HttpPost]
        [Route("Chat/SendMessage")]
        public async Task<IActionResult> SendMessageFromUser([FromBody] SendMessageViewModel model)
        {
            int currentUserId = GetCurrentUserId();
            int? dbSenderId = currentUserId > 0 ? currentUserId : null;
            string dbSenderName = currentUserId > 0 ? (User.Identity?.Name ?? "User") : (model.GuestName ?? "Khách");

            // Nếu là khách, bắt buộc phải có SessionId. Nếu Client không gửi thì gán tạm.
            string? dbSessionId = currentUserId > 0 ? null : model.GuestSessionId;

            var result = await _messageService.SendMessageAsync(dbSenderId, 1, model.Content, dbSenderName, dbSessionId);

            return result ? Json(new { success = true }) : StatusCode(500);
        }

        private int GetCurrentUserId()
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int uid))
                {
                    return uid;
                }
            }
            return 0;
        }
    }
}