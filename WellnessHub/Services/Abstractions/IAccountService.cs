using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IAccountService
{
    Task<(AccountDto? Account, string? Error)> RegisterAsync(RegisterModel model);
    Task<AccountDto?> ValidateCredentialsAsync(string email, string password);
    Task<AccountDto?> GetAsync(Guid accountId);
    Task<bool> ChangePasswordAsync(Guid accountId, string currentPassword, string newPassword);
    Task<bool> DeleteAccountAsync(Guid accountId);
}
