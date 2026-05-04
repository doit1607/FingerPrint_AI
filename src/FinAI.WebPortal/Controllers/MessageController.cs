using System.Security.Claims;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly FinAIDbContext _context;
        private readonly IHubContext<ChatHub> _hubContext;

        public MessageController(IMessageService messageService, FinAIDbContext context, IHubContext<ChatHub> hubContext)
        {
            _messageService = messageService;
            _context = context;
            _hubContext = hubContext;
        }
        [HttpGet]
        [Route("Admin/Messages")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Messages(string? activeId = null)
        {
            var adminIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (adminIdClaim == null || !Guid.TryParse(adminIdClaim.Value, out Guid adminId))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var allMessages = await _context.Messages
                .Where(m => m.ReceiverId == adminId || m.SenderId == adminId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            var conversations = new List<ConversationDto>();
            var userGroups = allMessages
                .Where(m => m.SenderId != null && m.ReceiverId != null)
                .GroupBy(m => m.SenderId == adminId ? m.ReceiverId : m.SenderId)
                .ToList();

            foreach (var group in userGroups)
            {
                var userId = group.Key ?? Guid.Empty;
                var user = await _context.Users.FindAsync(userId);
                if (user == null) continue;

                var lastMsg = group.First(); // Do đã sort ở trên
                conversations.Add(new ConversationDto
                {
                    Id = userId,
                    GuestSessionId = null,
                    UserId = userId,
                    UserName = $"{user.FirstName} {user.LastName}",
                    UserAvatar = user.AvatarUrl ?? "/assets/img/default-user.jpg",
                    LastMessage = lastMsg.Content,
                    LastMessageTime = lastMsg.CreatedAt,
                    UnreadCount = group.Count(m => !m.IsRead && m.ReceiverId == adminId),
                    Messages = group.OrderBy(m => m.CreatedAt).Select(MapToDto).ToList()
                });
            }

            // Nhóm B: Hội thoại với Khách (SenderId = null)
            var guestGroups = allMessages
                .Where(m => m.GuestSessionId != null) // Tin nhắn Khách <-> Admin
                .GroupBy(m => m.GuestSessionId)
                .ToList();

            foreach (var group in guestGroups)
            {
                var sessionId = group.Key;
                var lastMsg = group.First();

                // Tên hiển thị: Lấy SenderName của tin nhắn đầu tiên khách gửi (hoặc tin nhắn mới nhất)
                // Nếu Admin gửi tin thì SenderName là "Admin", nên phải tìm tin nào SenderId=null để lấy tên khách
                var guestName = group.FirstOrDefault(m => m.SenderId == null)?.SenderName ?? "Khách vãng lai";

                conversations.Add(new ConversationDto
                {
                    Id = Guid.Empty, // Khách không có User ID
                    GuestSessionId = sessionId, // Dùng cái này để định danh
                    UserId = Guid.Empty,
                    UserName = guestName,
                    UserAvatar = "/assets/img/default-user.jpg",
                    LastMessage = lastMsg.Content,
                    LastMessageTime = lastMsg.CreatedAt,
                    UnreadCount = group.Count(m => !m.IsRead && m.ReceiverId == adminId),
                    Messages = group.OrderBy(m => m.CreatedAt).Select(MapToDto).ToList()
                });
            }

            conversations = conversations.OrderByDescending(c => c.LastMessageTime).ToList();

            // 4. Chọn hội thoại active
            ConversationDto? activeConversation = null;
            if (!string.IsNullOrEmpty(activeId))
            {
                if (activeId.StartsWith("u_")) // User
                {
                    var guidString = activeId.Substring(2);
                    if (Guid.TryParse(guidString, out Guid uid))
                    {
                        activeConversation = conversations.FirstOrDefault(c => c.UserId == uid);
                    }
                }
                else if (activeId.StartsWith("g_")) // Guest
                {
                    string sid = activeId.Substring(2);
                    activeConversation = conversations.FirstOrDefault(c => c.GuestSessionId == sid);
                }
            }

            // Nếu không tìm thấy hoặc không chọn, lấy cái đầu tiên
            activeConversation ??= conversations.FirstOrDefault();

            var model = new MessageViewModel
            {
                Conversations = conversations,
                ActiveConversation = activeConversation,
                UnreadCount = conversations.Sum(c => c.UnreadCount)
            };

            return View(model);
        }

        [HttpPost]
        [Route("Admin/ReplyMessage")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReplyMessage([FromBody] ReplyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                Guid senderId = Guid.Empty;

                if (userIdClaim != null)
                {
                    Guid.TryParse(userIdClaim.Value, out senderId);
                }
                else
                {
                    var adminUser = await _context.Users.Include(u => u.Role).Where(u => u.Role.RoleName == "Admin").FirstOrDefaultAsync();

                    if (adminUser != null)
                    {
                        senderId = adminUser.UserId;
                    }
                    else
                    {
                        return BadRequest(new { message = "Lỗi: Không tìm thấy bất kỳ tài khoản Admin nào trong hệ thống!" });
                    }
                }

                var msg = new Message
                {
                    SenderId = senderId,
                    Content = model.Content,
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false,

                    ReceiverId = model.ReceiverUserId,
                    GuestSessionId = model.GuestSessionId
                };

                _context.Messages.Add(msg);
                await _context.SaveChangesAsync();

                string targetGroup = "";
                if (model.ReceiverUserId.HasValue)
                {
                    targetGroup = $"u_{model.ReceiverUserId}";
                }
                else
                {
                    targetGroup = $"g_{model.GuestSessionId}";
                }
                await _hubContext.Clients.Group(targetGroup).SendAsync("ReceiveMessage",senderId, "Admin Support", model.Content);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        private MessageDto MapToDto(Message m)
        {
            return new MessageDto
            {
                Id = m.MessageId,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                AttachmentUrl = m.AttachmentUrl,
                IsRead = m.IsRead,
                CreatedAt = m.CreatedAt,
                SenderName = m.SenderName,
                GuestSessionId = m.GuestSessionId
            };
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
        [Route("Admin/DeleteConversation")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConversation([FromBody] DeleteConversationRequest request)
        {
            // Xác thực Admin
            var adminId = await GetAdminIdAsync();
            if (adminId == Guid.Empty) return Unauthorized();

            try
            {
                IQueryable<Message> messagesToDelete;

                if (request.Type == "user")
                {
                    if (Guid.TryParse(request.Id, out Guid userId))
                    {
                        messagesToDelete = _context.Messages.Where(m =>
                            (m.SenderId == adminId && m.ReceiverId == userId) ||
                            (m.SenderId == userId && m.ReceiverId == adminId));
                    }
                    else
                    {
                        return BadRequest("ID người dùng không hợp lệ.");
                    }
                }
                else if (request.Type == "guest")
                {
                    messagesToDelete = _context.Messages.Where(m => m.GuestSessionId == request.Id);
                }
                else
                {
                    return BadRequest("Loại hội thoại không hợp lệ.");
                }

                _context.Messages.RemoveRange(messagesToDelete);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Đã xóa hội thoại thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi server: " + ex.Message });
            }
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

            if (result)
            {
                string groupId = currentUserId != Guid.Empty ? $"u_{currentUserId}" : $"g_{model.GuestSessionId}";


                string conversationId = currentUserId != Guid.Empty
                    ? currentUserId.ToString()
                    : model.GuestSessionId!;

                await _hubContext.Clients.Group(groupId)
                    .SendAsync("ReceiveMessage", conversationId, dbSenderName, model.Content);

                return Json(new { success = true });
            }

            return StatusCode(500);
        }

        [HttpGet]
        [Route("Admin/GetConversationHistory")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetConversationHistory(string type, string id)
        {
            var adminId = await GetAdminIdAsync();
            List<MessageDto> messages = new List<MessageDto>();

            if (type == "user")
            {
                if (Guid.TryParse(id, out Guid userId))
                {
                    messages = await _messageService.GetConversationHistoryAsync(adminId, userId, null);
                }
            }
            else if (type == "guest")
            {
               
                messages = await _messageService.GetConversationHistoryAsync(Guid.Empty, Guid.Empty, id);
            }

            return PartialView("_ChatHistory", messages);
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