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
        Task<List<MessageDto>> GetConversationHistoryAsync(Guid currentUserId, Guid otherUserId, string? guestSessionId);

        Task<bool> SendMessageAsync(Guid? senderId, Guid receiverId, string content, string senderName, string? guestSessionId);
    }
}
