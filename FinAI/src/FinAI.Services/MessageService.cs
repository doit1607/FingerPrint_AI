using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinAI.Services
{
    public class MessageService : IMessageService
    {
        private readonly FinAIDbContext _context;
        public MessageService(FinAIDbContext context) { _context = context; }

        public async Task<List<MessageDto>> GetConversationHistoryAsync(Guid currentUserId, Guid otherUserId, string? guestSessionId)
        {
            var query = _context.Messages.AsQueryable();

            if (currentUserId != Guid.Empty)
            {
                // LOGIC CHO USER ĐĂNG NHẬP (Lọc theo User ID)
                query = query.Where(m =>
                    (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                    (m.SenderId == otherUserId && m.ReceiverId == currentUserId));
            }
            else
            {
                // LOGIC CHO KHÁCH (Lọc theo Session ID)
                // Lấy tin nhắn có GuestSessionId khớp, HOẶC user trả lời cho session đó
                if (!string.IsNullOrEmpty(guestSessionId))
                {
                    query = query.Where(m => m.GuestSessionId == guestSessionId);
                }
                else
                {
                    return new List<MessageDto>(); // Không có session ID thì không trả về gì cả
                }
            }

            return await query.OrderBy(m => m.CreatedAt)
                .Select(m => new MessageDto
                {
                    Id = m.MessageId,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    SenderName = m.SenderName,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    GuestSessionId = m.GuestSessionId
                }).ToListAsync();
        }

        public async Task<bool> SendMessageAsync(Guid? senderId, Guid receiverId, string content, string senderName, string? guestSessionId)
        {
            try
            {
                var message = new Message
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = content,
                    SenderName = senderName,
                    GuestSessionId = guestSessionId, // <--- Lưu Session ID vào DB
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow,
                };
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
    }
}
