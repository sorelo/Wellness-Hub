using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IExerciseEntryRepository
{
    Task<IReadOnlyList<ExerciseEntry>> GetByDateAsync(Guid profileId, DateOnly date);
    Task<IReadOnlyList<ExerciseEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to);
    Task<ExerciseEntry?> GetByIdAsync(Guid profileId, Guid id);
    Task<double> SumCaloriesByDateAsync(Guid profileId, DateOnly date);
    Task AddAsync(ExerciseEntry entry);
    Task DeleteAsync(ExerciseEntry entry);
}
