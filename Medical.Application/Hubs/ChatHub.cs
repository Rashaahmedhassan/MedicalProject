using Medical.Domain.Entities;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.Chat
{

    public class ChatHub : Hub
    {

        public async Task JoinChat(int chatSessionId)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (userId == null || role == null)
                throw new HubException("Unauthorized");

            var groupName = $"chat_{chatSessionId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            await Clients
                .GroupExcept(groupName, Context.ConnectionId)
                .SendAsync($"{userName}Joined", new
                {
                    UserId = userId,
                    UserName = userName,
                    Role = role, // Doctor / Patient
                    JoinedAt = DateTime.UtcNow
                });
        }

        public async Task SendMessage(int chatSessionId, string messageText)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (userId == null || role == null)
                throw new HubException("Unauthorized");

            var groupName = $"chat_{chatSessionId}";

            await Clients.Group(groupName).SendAsync("ReceiveMessage", new
            {
                ChatSessionId = chatSessionId,
                SenderId = userId,
                SenderName = userName,
                SenderRole = role, // Doctor / Patient
                MessageText = messageText,
                SentAt = DateTime.UtcNow
            });
        }

        public async Task EditMessage(int chatSessionId, int messageId, string newMessageText)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null)
                throw new HubException("Unauthorized");

            var groupName = $"chat_{chatSessionId}";

            await Clients.Group(groupName).SendAsync("MessageEdited", new
            {
                MessageId = messageId,
                ChatSessionId = chatSessionId,
                NewMessageText = newMessageText,
                EditedBy = userId,
                Role = role,
                EditedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteMessage(int chatSessionId, int messageId)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null)
                throw new HubException("Unauthorized");

            var groupName = $"chat_{chatSessionId}";

            await Clients.Group(groupName).SendAsync("MessageDeleted", new
            {
                MessageId = messageId,
                ChatSessionId = chatSessionId,
                DeletedBy = userId,
                Role = role,
                DeletedAt = DateTime.UtcNow
            });
        }
       

    }

}
