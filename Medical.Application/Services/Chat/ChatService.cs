using Medical.Application.DTOs.Chating;
using Medical.Application.Interfaces;
using Medical.Application.Services;
using Microsoft.AspNetCore.SignalR;
using Medical.Domain.Entities;

namespace Medical.Application.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;
        private readonly IHubContext<ChatHub> _hubContext;


        public ChatService(IChatRepository chatRepository,IHubContext<ChatHub> hubContext)
        {
            _chatRepository = chatRepository;
            _hubContext = hubContext;
        }

        public async Task SendMessageAsync(SendMessageDto dto)
        {
            var message = new ChatMessage
            {
                ChatSessionId = dto.ChatSessionId,
                SenderId = dto.SenderId,
                MessageText = dto.MessageText,
                MessageType = dto.MessageType,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _chatRepository.AddMessageAsync(message);

            await _hubContext.Clients.Group(dto.ChatSessionId.ToString())
                .SendAsync("ReceiveMessage", new
                {
                    SenderId = message.SenderId,
                    MessageText = message.MessageText,
                    MessageType = message.MessageType,
                    SentAt = message.SentAt
                });


        }

        public async Task<List<ChatMessageDto>> GetChatAsync(int chatSessionId)
        {
            var messages = await _chatRepository.GetChatBySessionAsync(chatSessionId);

            return messages.Select(m => new ChatMessageDto
            {
                SenderId = m.SenderId,
                MessageText = m.MessageText,
                MessageType = m.MessageType,
                SentAt = m.SentAt,
                IsRead = m.IsRead
            }).ToList();
        }

        public async Task EditMessageAsync(EditMessageDto dto)
        {
            var message = await _chatRepository.GetMessageByIdAsync(dto.MessageId);

            if (message == null)
                throw new Exception("Message not found");

            message.MessageText = dto.NewMessageText;
            message.SentAt = DateTime.UtcNow;

            await _chatRepository.UpdateMessageAsync(message);

            await _hubContext.Clients.Group(message.ChatSessionId.ToString())
                .SendAsync("UpdateMessage", new
                {
                    MessageId = message.Id,
                    NewMessageText = message.MessageText,
                    SentAt = message.SentAt
                });
        }

        public async Task DeleteMessageAsync(int messageId)
        {
            var message = await _chatRepository.GetMessageByIdAsync(messageId);

            if (message == null)
                throw new Exception("Message not found");

            await _chatRepository.DeleteMessageAsync(message);

            await _hubContext.Clients.Group(message.ChatSessionId.ToString())
                .SendAsync("DeleteMessage", new
                {
                    MessageId = message.Id
                });


        }

    }

}
