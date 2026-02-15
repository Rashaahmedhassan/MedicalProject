using Medical.Application.DTOs.Chating;
using Medical.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Interfaces
{
    public interface IChatService
    {
        Task SendMessageAsync(SendMessageDto dto);
        Task<List<ChatMessageDto>> GetChatAsync(int chatSessionId);
        Task EditMessageAsync(EditMessageDto dto);
        Task DeleteMessageAsync(int messageId);
    }

}

