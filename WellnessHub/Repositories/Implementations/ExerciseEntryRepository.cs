using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class ExerciseEntryRepository(WellnessDbContext db) : IExerciseEntryRepository
{
    public async Task<IReadOnlyList<ExerciseEntry>> GetByDateAsync(Guid profileId, DateOnly date) =>
        await db.ExerciseEntries.AsNoTracking().Include(e => e.Exercise)
            .Where(e => e.ProfileId == profileId && e.Date == date)
            .OrderBy(e => e.CreatedAt).ToListAsync();

    public async Task<IReadOnlyList<ExerciseEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to) =>
        await db.ExerciseEntries.AsNoTracking()
            .Where(e => e.ProfileId == profileId && e.Date >= from && e.Date <= to).ToListAsync();

    public Task<ExerciseEntry?> GetByIdAsync(Guid profileId, Guid id) =>
        db.ExerciseEntries.FirstOrDefaultAsync(e => e.Id == id && e.ProfileId == profileId);

    public Task<double> SumCaloriesByDateAsync(Guid profileId, DateOnly date) =>
        db.ExerciseEntries.Where(e => e.ProfileId == profileId && e.Date == date).SumAsync(e => e.CaloriesBurned);

    public async Task AddAsync(ExerciseEntry entry)
    {
        db.ExerciseEntries.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(ExerciseEntry entry)
    {
        db.ExerciseEntries.Remove(entry);
        await db.SaveChangesAsync();
    }
}
