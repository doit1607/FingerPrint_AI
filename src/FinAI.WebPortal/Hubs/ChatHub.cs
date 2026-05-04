using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace FinAI.WebPortal.Hubs // Đảm bảo namespace đúng với dự án của bạn
{
    public class ChatHub : Hub
    {
        // 1. Tham gia vào cuộc hội thoại
        // conversationId: sẽ là "u_5" (nếu là User 5) hoặc "g_guest_xyz" (nếu là Khách)
        public async Task JoinConversation(string conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId);
        }

        // 2. Rời khỏi cuộc hội thoại
        public async Task LeaveConversation(string conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId);
        }

        // 3. Gửi tin nhắn
        // targetGroupId: Gửi đến nhóm nào ("u_5" hoặc "g_guest_xyz")
        public async Task SendMessage(string targetGroupId, string senderId, string senderName, string message)
        {
            // Gửi sự kiện "ReceiveMessage" cho tất cả người trong nhóm (Bao gồm cả Admin và User/Khách)
            await Clients.Group(targetGroupId)
                .SendAsync("ReceiveMessage", senderId, senderName, message);
        }
    }
}