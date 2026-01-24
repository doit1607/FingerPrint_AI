using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static FinAI.WebPortal.Controllers.AdminController;

namespace FinAI.WebPortal.Controllers
{
    public class MessageController : Controller
    {
        private readonly FinAIDbContext _context;

        public MessageController(FinAIDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Route("Chat/SendMessage")]
        public async Task<IActionResult> SendMessageFromUser([FromBody] SendMessageViewModel model)
        {
            if (model == null)
                return BadRequest(new { success = false, message = "Dữ liệu gửi lên không hợp lệ (model null)" });

            int senderId = 0;
            string senderName = "Khách";
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int uid))
                {
                    senderId = uid;
                    senderName = User.Identity.Name ?? "User";
                }
            }

            var receiverId = 1; // Replace with actual receiver ID logic

            var message = new Message
            {
                SenderId = senderId, // id của người gửi (user hoặc admin)
                ReceiverId = receiverId, // id của người nhận (admin hoặc user)
                Content = model.Content,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                // Nếu có trường ConversationId trong bảng Message thì lưu luôn
                // ConversationId = model.ConversationId
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
