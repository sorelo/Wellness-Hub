using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class NotificationRepository(WellnessDbContext db) : INotificationRepository
{
    public async Task<IReadOnlyList<Notification>> GetRecentAsync(Guid profileId, int take) =>
        await db.Notifications.AsNoTracking().Where(n => n.ProfileId == profileId)
            .OrderByDescending(n => n.CreatedAt).Take(take).ToListAsync();

    public Task<int> CountUnreadAsync(Guid profileId) =>
        db.Notifications.CountAsync(n => n.ProfileId == profileId && !n.IsRead);

    public Task<bool> ExistsByDedupKeyAsync(Guid profileId, string dedupKey) =>
        db.Notifications.AnyAsync(n => n.ProfileId == profileId && n.DedupKey == dedupKey);

    public async Task AddAsync(Notification notification)
    {
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
    }

    public async Task MarkReadAsync(Guid profileId, Guid id)
    {
        var n = await db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.ProfileId == profileId);
        if (n is null) return;
        n.IsRead = true;
        await db.SaveChangesAsync();
    }

    public Task MarkAllReadAsync(Guid profileId) =>
        db.Notifications.Where(n => n.ProfileId == profileId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

    public Task ClearAsync(Guid profileId) =>
        db.Notifications.Where(n => n.ProfileId == profileId).ExecuteDeleteAsync();
}
