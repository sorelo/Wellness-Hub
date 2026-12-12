using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IExerciseRepository
{
    Task<IReadOnlyList<Exercise>> GetVisibleAsync(Guid accountId);
    Task<Exercise?> GetByIdVisibleAsync(Guid accountId, Guid id);
    Task<Exercise?> GetOwnedByIdAsync(Guid accountId, Guid id);
    Task AddAsync(Exercise exercise);
    Task UpdateAsync(Exercise exercise);
    Task DeleteAsync(Exercise exercise);
    Task<bool> IsUsedInEntriesAsync(Guid exerciseId);
}
