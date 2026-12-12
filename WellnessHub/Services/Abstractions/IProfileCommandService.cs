using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IProfileCommandService
{
    Task<ProfileDto> CreateAsync(Guid accountId, ProfileFormModel model);
    Task<ProfileDto?> UpdateAsync(Guid accountId, ProfileFormModel model);
    Task<ProfileDeleteResult> DeleteWithFallbackAsync(Guid accountId, Guid profileId, Guid? currentProfileId);
}
