using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class ExerciseRepository(WellnessDbContext db) : IExerciseRepository
{
    public async Task<IReadOnlyList<Exercise>> GetVisibleAsync(Guid accountId) =>
        await db.Exercises.AsNoTracking()
            .Where(e => e.CreatedByAccountId == null || e.CreatedByAccountId == accountId)
            .OrderBy(e => e.Category).ThenBy(e => e.Name).ToListAsync();

    public Task<Exercise?> GetByIdVisibleAsync(Guid accountId, Guid id) =>
        db.Exercises.AsNoTracking().FirstOrDefaultAsync(e =>
            e.Id == id && (e.CreatedByAccountId == null || e.CreatedByAccountId == accountId));

    public Task<Exercise?> GetOwnedByIdAsync(Guid accountId, Guid id) =>
        db.Exercises.FirstOrDefaultAsync(e => e.Id == id && e.CreatedByAccountId == accountId);

    public async Task AddAsync(Exercise exercise)
    {
        db.Exercises.Add(exercise);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Exercise exercise)
    {
        db.Exercises.Update(exercise);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Exercise exercise)
    {
        db.Exercises.Remove(exercise);
        await db.SaveChangesAsync();
    }

    public Task<bool> IsUsedInEntriesAsync(Guid exerciseId) =>
        db.ExerciseEntries.AnyAsync(e => e.ExerciseId == exerciseId);
}
