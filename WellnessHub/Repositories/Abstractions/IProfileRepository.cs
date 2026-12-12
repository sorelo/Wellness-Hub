using WellnessHub.Database.Entities;

namespace WellnessHub.Repositories.Abstractions;

public interface IProfileRepository
{
    Task<IReadOnlyList<Profile>> GetByAccountAsync(Guid accountId);
    Task<Profile?> GetByIdAsync(Guid accountId, Guid profileId);
    Task AddAsync(Profile profile);
    Task UpdateAsync(Profile profile);
    Task DeleteAsync(Profile profile);
    Task UpdateWeightAsync(Guid profileId, double weightKg);
}
