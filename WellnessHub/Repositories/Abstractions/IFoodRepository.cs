using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IFoodRepository
{
    Task<IReadOnlyList<Food>> GetVisibleAsync(Guid accountId, string? category, bool onlyCustom);
    Task<Food?> GetByIdVisibleAsync(Guid accountId, Guid id);
    Task<Food?> GetOwnedByIdAsync(Guid accountId, Guid id);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
    Task<IReadOnlyList<Food>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<IReadOnlyList<string>> GetNamesByOwnerAsync(Guid? accountId);
    Task AddAsync(Food food);
    Task AddRangeAsync(IEnumerable<Food> foods);
    Task UpdateAsync(Food food);
    Task DeleteAsync(Food food);
    Task<bool> IsUsedInMealsAsync(Guid foodId);
}
