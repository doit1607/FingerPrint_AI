using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace FinAI.WebPortal.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(long userId, long senderId, string senderName, string message)
        {
            await Clients.Group($"user_{userId}")
                .SendAsync("ReceiveMessage", senderId, senderName, message);
        }

        public async Task JoinUserGroup(long userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        }

        public async Task LeaveUserGroup(long userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
        }
    }
}