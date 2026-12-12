using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IWellnessEntryRepository
{
    Task<WellnessEntry?> GetByDateAsync(Guid profileId, DateOnly date);
    Task<IReadOnlyList<WellnessEntry>> GetFromDateAsync(Guid profileId, DateOnly from);
    Task<IReadOnlyList<WellnessEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to);
    Task<WellnessEntry?> GetByIdAsync(Guid profileId, Guid id);
    Task AddAsync(WellnessEntry entry);
    Task UpdateAsync(WellnessEntry entry);
    Task DeleteAsync(WellnessEntry entry);
}
