using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IAuthSessionService
{
    Task SignInAsync(AccountDto account, Guid? profileId, bool rememberMe = true);
    Task SignOutAsync();
    Task<ProfileDto?> GetActiveProfileAsync(Guid accountId, Guid? currentProfileId);
}
