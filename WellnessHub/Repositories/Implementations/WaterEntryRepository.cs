using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class WaterEntryRepository(WellnessDbContext db) : IWaterEntryRepository
{
    public async Task<IReadOnlyList<WaterEntry>> GetByDateAsync(Guid profileId, DateOnly date) =>
        await db.WaterEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date == date)
            .OrderBy(w => w.CreatedAt).ToListAsync();

    public async Task<IReadOnlyList<WaterEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to) =>
        await db.WaterEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date >= from && w.Date <= to).ToListAsync();

    public Task<int> SumByDateAsync(Guid profileId, DateOnly date) =>
        db.WaterEntries.Where(w => w.ProfileId == profileId && w.Date == date).SumAsync(w => w.AmountMl);

    public Task<WaterEntry?> GetLatestByDateAsync(Guid profileId, DateOnly date) =>
        db.WaterEntries.Where(w => w.ProfileId == profileId && w.Date == date)
            .OrderByDescending(w => w.CreatedAt).FirstOrDefaultAsync();

    public async Task AddAsync(WaterEntry entry)
    {
        db.WaterEntries.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(WaterEntry entry)
    {
        db.WaterEntries.Remove(entry);
        await db.SaveChangesAsync();
    }
}
