using WellnessHub.Database.Enums;

namespace WellnessHub.Services.Abstractions;

public interface INotificationWriter
{
    Task<bool> CreateAsync(Guid profileId, string title, string message, NotificationType type, string? dedupKey = null);
    Task MarkReadAsync(Guid profileId, Guid id);
    Task MarkAllReadAsync(Guid profileId);
    Task ClearAsync(Guid profileId);
}
