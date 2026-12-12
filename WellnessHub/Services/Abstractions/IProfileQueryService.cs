using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IProfileQueryService
{
    Task<IReadOnlyList<ProfileDto>> GetProfilesAsync(Guid accountId);
    Task<ProfileDto?> GetAsync(Guid accountId, Guid profileId);
    Task<IReadOnlyList<ProfileCardModel>> GetProfileCardsAsync(Guid accountId, Guid? activeProfileId);
    Task<ProfileFormModel> GetCreateFormModelAsync(Guid accountId);
    Task<ProfileFormModel?> GetEditFormModelAsync(Guid accountId, Guid profileId);
}
