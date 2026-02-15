using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly MedicalDbContext _context;

    public NotificationRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
    }

    public async Task<List<Notification>> GetByUserIdAsync(string userId)
    {
        return await _context.Notifications
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }
}