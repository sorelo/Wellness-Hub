using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class WeightEntryRepository(WellnessDbContext db) : IWeightEntryRepository
{
    public async Task<IReadOnlyList<WeightEntry>> GetFromDateAsync(Guid profileId, DateOnly from) =>
        await db.WeightEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date >= from)
            .OrderBy(w => w.Date).ToListAsync();

    public async Task<IReadOnlyList<WeightEntry>> GetAllOrderedAsync(Guid profileId) =>
        await db.WeightEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId)
            .OrderBy(w => w.Date).ToListAsync();

    public Task<WeightEntry?> GetByDateAsync(Guid profileId, DateOnly date) =>
        db.WeightEntries.FirstOrDefaultAsync(w => w.ProfileId == profileId && w.Date == date);

    public async Task<IReadOnlyList<WeightEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to) =>
        await db.WeightEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date >= from && w.Date <= to).ToListAsync();

    public Task<WeightEntry?> GetByIdAsync(Guid profileId, Guid id) =>
        db.WeightEntries.FirstOrDefaultAsync(w => w.Id == id && w.ProfileId == profileId);

    public Task<DateOnly?> GetLatestDateExcludingAsync(Guid profileId, Guid excludeId) =>
        db.WeightEntries.Where(w => w.ProfileId == profileId && w.Id != excludeId)
            .OrderByDescending(w => w.Date).Select(w => (DateOnly?)w.Date).FirstOrDefaultAsync();

    public async Task AddAsync(WeightEntry entry)
    {
        db.WeightEntries.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(WeightEntry entry)
    {
        db.WeightEntries.Update(entry);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(WeightEntry entry)
    {
        db.WeightEntries.Remove(entry);
        await db.SaveChangesAsync();
    }
}
