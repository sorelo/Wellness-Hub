using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IWeightEntryRepository
{
    Task<IReadOnlyList<WeightEntry>> GetFromDateAsync(Guid profileId, DateOnly from);
    Task<IReadOnlyList<WeightEntry>> GetAllOrderedAsync(Guid profileId);
    Task<WeightEntry?> GetByDateAsync(Guid profileId, DateOnly date);
    Task<IReadOnlyList<WeightEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to);
    Task<WeightEntry?> GetByIdAsync(Guid profileId, Guid id);
    Task<DateOnly?> GetLatestDateExcludingAsync(Guid profileId, Guid excludeId);
    Task AddAsync(WeightEntry entry);
    Task UpdateAsync(WeightEntry entry);
    Task DeleteAsync(WeightEntry entry);
}
