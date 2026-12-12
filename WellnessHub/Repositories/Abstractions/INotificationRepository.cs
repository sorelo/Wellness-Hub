using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> GetRecentAsync(Guid profileId, int take);
    Task<int> CountUnreadAsync(Guid profileId);
    Task<bool> ExistsByDedupKeyAsync(Guid profileId, string dedupKey);
    Task AddAsync(Notification notification);
    Task MarkReadAsync(Guid profileId, Guid id);
    Task MarkAllReadAsync(Guid profileId);
    Task ClearAsync(Guid profileId);
}
