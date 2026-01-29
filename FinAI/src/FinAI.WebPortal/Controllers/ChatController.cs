using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using FinAI.WebPortal.Hubs;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers;

[Route("Chat")]
public class ChatController : Controller
{
    private readonly IHubContext<ChatHub> _hubContext;
    // Simple in-memory store for demo. Replace with DB for production.
    private static readonly Dictionary<string, List<MessageDto>> _guestMessages = new();

    public ChatController(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    // GET: /Chat/GetHistory?guestSessionId=...
    [HttpGet("GetHistory")]
    public IActionResult GetHistory([FromQuery] string guestSessionId)
    {
        if (string.IsNullOrEmpty(guestSessionId))
            return Json(new { success = true, data = new List<object>() });

        _guestMessages.TryGetValue(guestSessionId, out var list);
        list ??= new List<MessageDto>();

        return Json(new { success = true, data = list });
    }

    // POST: /Chat/SendMessage
    [HttpPost("SendMessage")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageViewModel request)
    {
        if (request == null) return BadRequest(new { success = false, message = "Invalid payload" });

        // Build message DTO
        var message = new MessageDto
        {
            Id = new Random().Next(1, int.MaxValue),
            SenderId = null, // guest -> null
            SenderName = request.GuestName ?? "Guest",
            Content = request.Content,
            CreatedAt = DateTime.UtcNow,
            GuestSessionId = request.GuestSessionId
        };

        // Store in memory for the guest session
        if (!string.IsNullOrEmpty(request.GuestSessionId))
        {
            lock (_guestMessages)
            {
                if (!_guestMessages.TryGetValue(request.GuestSessionId, out var list))
                {
                    list = new List<MessageDto>();
                    _guestMessages[request.GuestSessionId] = list;
                }
                list.Add(message);
            }
        }

        // Send to Admin group (you can change target group logic)
        var groupId = string.IsNullOrEmpty(request.GuestSessionId)
            ? $"u_{request.ReceiverUserId}" // if future support for logged-in users
            : $"g_{request.GuestSessionId}";

        // Broadcast to the group so Admin (and other group members) receive it
        await _hubContext.Clients.Group(groupId)
            .SendAsync("ReceiveMessage", message.SenderId, message.SenderName, message.Content);

        return Ok(new { success = true });
    }
}

public class SendMessageViewModel
{
    public string Content { get; set; } = string.Empty;
    public string? GuestName { get; set; }
    public string? GuestSessionId { get; set; }
    public int? ReceiverUserId { get; set; }
}

public class MessageDto
{
    public int Id { get; set; }
    public int? SenderId { get; set; }
    public string? SenderName { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? GuestSessionId { get; set; }
}