using WellnessHub.Database.Entities;
using WellnessHub.Database.Enums;

namespace WellnessHub.Repositories.Abstractions;

public interface IMealEntryRepository
{
    Task<IReadOnlyList<MealEntry>> GetByDateAsync(Guid profileId, DateOnly date);
    Task<IReadOnlyList<MealEntry>> GetByDateAndMealAsync(Guid profileId, DateOnly date, MealType? mealType);
    Task<IReadOnlyList<MealEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to, bool includeFood = false);
    Task<MealEntry?> GetByIdAsync(Guid profileId, Guid id, bool includeFood = false);
    Task<IReadOnlyList<DateOnly>> GetDistinctDatesUpToAsync(Guid profileId, DateOnly maxDate);
    Task<int> CountDistinctDaysAsync(Guid profileId);
    Task<IReadOnlyList<Guid>> GetFrequentFoodIdsAsync(Guid profileId, int take);
    Task AddAsync(MealEntry entry);
    Task AddRangeAsync(IEnumerable<MealEntry> entries);
    Task UpdateAsync(MealEntry entry);
    Task DeleteAsync(MealEntry entry);
}
