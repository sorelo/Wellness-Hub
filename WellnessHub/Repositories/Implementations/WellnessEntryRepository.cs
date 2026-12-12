using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class WellnessEntryRepository(WellnessDbContext db) : IWellnessEntryRepository
{
    public Task<WellnessEntry?> GetByDateAsync(Guid profileId, DateOnly date) =>
        db.WellnessEntries.AsNoTracking().FirstOrDefaultAsync(w => w.ProfileId == profileId && w.Date == date);

    public async Task<IReadOnlyList<WellnessEntry>> GetFromDateAsync(Guid profileId, DateOnly from) =>
        await db.WellnessEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date >= from)
            .OrderByDescending(w => w.Date).ToListAsync();

    public async Task<IReadOnlyList<WellnessEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to) =>
        await db.WellnessEntries.AsNoTracking()
            .Where(w => w.ProfileId == profileId && w.Date >= from && w.Date <= to).ToListAsync();

    public Task<WellnessEntry?> GetByIdAsync(Guid profileId, Guid id) =>
        db.WellnessEntries.FirstOrDefaultAsync(w => w.Id == id && w.ProfileId == profileId);

    public async Task AddAsync(WellnessEntry entry)
    {
        db.WellnessEntries.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(WellnessEntry entry)
    {
        db.WellnessEntries.Update(entry);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(WellnessEntry entry)
    {
        db.WellnessEntries.Remove(entry);
        await db.SaveChangesAsync();
    }
}
