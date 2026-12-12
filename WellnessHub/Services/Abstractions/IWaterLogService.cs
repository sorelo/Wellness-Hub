using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IWaterLogService
{
    Task AddWaterAsync(ProfileDto profile, DateOnly date, int amountMl);
    Task<bool> UndoLastWaterAsync(Guid profileId, DateOnly date);
}
