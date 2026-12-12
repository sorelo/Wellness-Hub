using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IWaterEntryRepository
{
    Task<IReadOnlyList<WaterEntry>> GetByDateAsync(Guid profileId, DateOnly date);
    Task<IReadOnlyList<WaterEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to);
    Task<int> SumByDateAsync(Guid profileId, DateOnly date);
    Task<WaterEntry?> GetLatestByDateAsync(Guid profileId, DateOnly date);
    Task AddAsync(WaterEntry entry);
    Task DeleteAsync(WaterEntry entry);
}
