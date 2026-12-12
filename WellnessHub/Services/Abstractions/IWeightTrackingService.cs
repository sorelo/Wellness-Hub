using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IWeightTrackingService
{
    Task LogWeightAsync(ProfileDto profile, WeightLogModel model);
    Task<bool> DeleteWeightAsync(Guid profileId, Guid id);
}
