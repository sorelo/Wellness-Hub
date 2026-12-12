using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class FoodRepository(WellnessDbContext db) : IFoodRepository
{
    public async Task<IReadOnlyList<Food>> GetVisibleAsync(Guid accountId, string? category, bool onlyCustom)
    {
        var query = db.Foods.AsNoTracking()
            .Where(f => f.CreatedByAccountId == null || f.CreatedByAccountId == accountId);
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(f => f.Category == category);
        if (onlyCustom) query = query.Where(f => f.CreatedByAccountId == accountId);
        return await query.ToListAsync();
    }

    public Task<Food?> GetByIdVisibleAsync(Guid accountId, Guid id) =>
        db.Foods.AsNoTracking().FirstOrDefaultAsync(f =>
            f.Id == id && (f.CreatedByAccountId == null || f.CreatedByAccountId == accountId));

    public Task<Food?> GetOwnedByIdAsync(Guid accountId, Guid id) =>
        db.Foods.FirstOrDefaultAsync(f => f.Id == id && f.CreatedByAccountId == accountId);

    public async Task<IReadOnlyList<string>> GetCategoriesAsync() =>
        await db.Foods.Select(f => f.Category).Distinct().OrderBy(c => c).ToListAsync();

    public async Task<IReadOnlyList<Food>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var list = ids.ToList();
        return list.Count == 0 ? [] : await db.Foods.AsNoTracking().Where(f => list.Contains(f.Id)).ToListAsync();
    }

    public async Task<IReadOnlyList<string>> GetNamesByOwnerAsync(Guid? accountId) =>
        await db.Foods.Where(f => f.CreatedByAccountId == accountId).Select(f => f.Name).ToListAsync();

    public async Task AddAsync(Food food)
    {
        db.Foods.Add(food);
        await db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Food> foods)
    {
        db.Foods.AddRange(foods);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Food food)
    {
        db.Foods.Update(food);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Food food)
    {
        db.Foods.Remove(food);
        await db.SaveChangesAsync();
    }

    public Task<bool> IsUsedInMealsAsync(Guid foodId) =>
        db.MealEntries.AnyAsync(m => m.FoodId == foodId);
}
