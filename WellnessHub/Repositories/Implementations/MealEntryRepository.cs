using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Database.Enums;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class MealEntryRepository(WellnessDbContext db) : IMealEntryRepository
{
    public async Task<IReadOnlyList<MealEntry>> GetByDateAsync(Guid profileId, DateOnly date) =>
        await db.MealEntries.AsNoTracking().Include(m => m.Food)
            .Where(m => m.ProfileId == profileId && m.Date == date)
            .OrderBy(m => m.CreatedAt).ToListAsync();

    public async Task<IReadOnlyList<MealEntry>> GetByDateAndMealAsync(Guid profileId, DateOnly date, MealType? mealType)
    {
        var query = db.MealEntries.AsNoTracking().Where(m => m.ProfileId == profileId && m.Date == date);
        if (mealType is { } type) query = query.Where(m => m.MealType == type);
        return await query.ToListAsync();
    }

    public async Task<IReadOnlyList<MealEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to, bool includeFood = false)
    {
        var query = db.MealEntries.AsNoTracking().Where(m => m.ProfileId == profileId && m.Date >= from && m.Date <= to);
        if (includeFood) query = query.Include(m => m.Food);
        return await query.ToListAsync();
    }

    public Task<MealEntry?> GetByIdAsync(Guid profileId, Guid id, bool includeFood = false)
    {
        var query = db.MealEntries.AsQueryable();
        if (includeFood) query = query.Include(m => m.Food);
        return query.FirstOrDefaultAsync(m => m.Id == id && m.ProfileId == profileId);
    }

    public async Task<IReadOnlyList<DateOnly>> GetDistinctDatesUpToAsync(Guid profileId, DateOnly maxDate) =>
        await db.MealEntries.Where(m => m.ProfileId == profileId && m.Date <= maxDate)
            .Select(m => m.Date).Distinct().ToListAsync();

    public Task<int> CountDistinctDaysAsync(Guid profileId) =>
        db.MealEntries.Where(m => m.ProfileId == profileId).Select(m => m.Date).Distinct().CountAsync();

    public async Task<IReadOnlyList<Guid>> GetFrequentFoodIdsAsync(Guid profileId, int take) =>
        await db.MealEntries.Where(m => m.ProfileId == profileId)
            .GroupBy(m => m.FoodId)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count).Take(take)
            .Select(g => g.Key).ToListAsync();

    public async Task AddAsync(MealEntry entry)
    {
        db.MealEntries.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<MealEntry> entries)
    {
        db.MealEntries.AddRange(entries);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(MealEntry entry)
    {
        db.MealEntries.Update(entry);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(MealEntry entry)
    {
        db.MealEntries.Remove(entry);
        await db.SaveChangesAsync();
    }
}
