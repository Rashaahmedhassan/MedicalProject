using Medical.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Interfaces
{
    public interface IChatRepository
    {
        Task AddMessageAsync(ChatMessage message);
        Task<List<ChatMessage>> GetChatBySessionAsync(int chatSessionId);
        Task<ChatMessage?> GetMessageByIdAsync(int messageId);
        Task UpdateMessageAsync(ChatMessage message);
        Task DeleteMessageAsync(ChatMessage message);
    }
}

