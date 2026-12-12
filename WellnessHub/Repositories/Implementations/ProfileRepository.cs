using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class ProfileRepository(WellnessDbContext db) : IProfileRepository
{
    public async Task<IReadOnlyList<Profile>> GetByAccountAsync(Guid accountId) =>
        await db.Profiles.Where(p => p.AccountId == accountId).OrderBy(p => p.CreatedAt).ToListAsync();

    public Task<Profile?> GetByIdAsync(Guid accountId, Guid profileId) =>
        db.Profiles.FirstOrDefaultAsync(p => p.Id == profileId && p.AccountId == accountId);

    public async Task AddAsync(Profile profile)
    {
        db.Profiles.Add(profile);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Profile profile)
    {
        db.Profiles.Update(profile);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Profile profile)
    {
        db.Profiles.Remove(profile);
        await db.SaveChangesAsync();
    }

    public async Task UpdateWeightAsync(Guid profileId, double weightKg)
    {
        var tracked = await db.Profiles.FirstOrDefaultAsync(p => p.Id == profileId);
        if (tracked is null) return;
        tracked.WeightKg = weightKg;
        await db.SaveChangesAsync();
    }
}
