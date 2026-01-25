using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IMessageService
    {
        Task<List<MessageDto>> GetConversationHistoryAsync(int currentUserId, int otherUserId, string? guestSessionId);

        Task<bool> SendMessageAsync(int? senderId, int receiverId, string content, string senderName, string? guestSessionId);
    }
}
