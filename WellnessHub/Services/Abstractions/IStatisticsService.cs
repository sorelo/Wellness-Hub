using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IStatisticsService
{
    Task<IReadOnlyList<DailyStat>> GetSeriesAsync(Guid profileId, DateOnly from, DateOnly to);
    Task<StatisticsModel> GetStatisticsAsync(ProfileDto profile, int days);
    Task<int> GetStreakAsync(Guid profileId, DateOnly today);
    Task<DashboardModel> GetDashboardAsync(ProfileDto profile, DateOnly today);
    Task<byte[]> ExportCsvAsync(ProfileDto profile, DateOnly from, DateOnly to);
}
