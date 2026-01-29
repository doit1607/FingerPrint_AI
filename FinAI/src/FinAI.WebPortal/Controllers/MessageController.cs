using System.Security.Claims;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly FinAIDbContext _context;

        public MessageController(IMessageService messageService, FinAIDbContext context)
        {
            _messageService = messageService;
            _context = context;
        }

        [HttpGet]
        [Route("Chat/GetHistory")]
        public async Task<IActionResult> GetChatHistory([FromQuery] string? guestSessionId)
        {
            Guid currentUserId = GetCurrentUserId();

            Guid adminId = await GetAdminIdAsync();

            if (adminId == Guid.Empty)
            {
                return Json(new { success = false, message = "Hệ thống chưa có Admin hỗ trợ." });
            }

            var messages = await _messageService.GetConversationHistoryAsync(currentUserId, adminId, guestSessionId);

            return Json(new { success = true, data = messages });
        }

        [HttpPost]
        [Route("Chat/SendMessage")]
        public async Task<IActionResult> SendMessageFromUser([FromBody] SendMessageViewModel model)
        {
            Guid currentUserId = GetCurrentUserId();
            Guid? dbSenderId = currentUserId != Guid.Empty ? currentUserId : null;

            string dbSenderName = currentUserId != Guid.Empty
                ? (User.Identity?.Name ?? "User")
                : (model.GuestName ?? "Khách");

            string? dbSessionId = currentUserId != Guid.Empty ? null : model.GuestSessionId;

            Guid adminReceiverId = await GetAdminIdAsync();

            if (adminReceiverId == Guid.Empty)
            {
                return StatusCode(500, new { success = false, message = "Không tìm thấy Admin để nhận tin nhắn." });
            }

            var result = await _messageService.SendMessageAsync(
                dbSenderId,
                adminReceiverId,
                model.Content,
                dbSenderName,
                dbSessionId
            );

            return result ? Json(new { success = true }) : StatusCode(500);
        }
        private async Task<Guid> GetAdminIdAsync()
        {
            var adminUser = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "Admin")
                .Select(u => u.UserId) 
                .FirstOrDefaultAsync();

            return adminUser != Guid.Empty ? adminUser : Guid.Empty;
        }

        private Guid GetCurrentUserId()
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid uid))
                {
                    return uid;
                }
            }
            return Guid.Empty;
        }
    }
}