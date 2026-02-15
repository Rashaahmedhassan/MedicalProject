using Medical.Domain.Entities;

namespace Medical.Domain.IRepositories;

public interface INotificationRepository
{
    Task CreateAsync(Notification notification);
    Task<List<Notification>> GetByUserIdAsync(string userId);
    Task CommitAsync();
}