using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IWellnessTrackingService
{
    Task SaveWellnessAsync(ProfileDto profile, WellnessFormModel model);
    Task<bool> DeleteWellnessAsync(Guid profileId, Guid id);
}
