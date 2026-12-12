using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface INotificationReader
{
    Task<IReadOnlyList<NotificationDto>> GetAsync(Guid profileId, int take = 50);
    Task<int> CountUnreadAsync(Guid profileId);
}
