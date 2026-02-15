using Medical.Application.Interfaces;
using Medical.Domain.Entities;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class ChatRepository : IChatRepository
{
    private readonly MedicalDbContext _context;

    public ChatRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task AddMessageAsync(ChatMessage message)
    {
        await _context.ChatMessages.AddAsync(message);
        await _context.SaveChangesAsync();
    }



    public async Task<List<ChatMessage>> GetChatBySessionAsync(int chatSessionId)
    {
        return await _context.ChatMessages
                   .Where(m => m.ChatSessionId == chatSessionId)
                   .OrderBy(m => m.SentAt)
                   .AsNoTracking()
                   .ToListAsync();
    }


    public async Task<ChatMessage?> GetMessageByIdAsync(int messageId)
    {
        return await _context.ChatMessages
            .FirstOrDefaultAsync(m => m.Id == messageId);
    }

    public async Task UpdateMessageAsync(ChatMessage message)
    {
        _context.ChatMessages.Update(message);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMessageAsync(ChatMessage message)
    {
        _context.ChatMessages.Remove(message);
        await _context.SaveChangesAsync();
    }

}
