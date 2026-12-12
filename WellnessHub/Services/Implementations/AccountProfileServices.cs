using Microsoft.AspNetCore.Identity;
using WellnessHub.Database.Entities;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Mappings;

namespace WellnessHub.Services.Implementations;

/// <summary>Gestionarea conturilor. Parolele sunt stocate exclusiv ca hash (PBKDF2).</summary>
public class AccountService(IAccountRepository accountRepo, IPasswordHasher<Account> hasher) : IAccountService
{
    public async Task<(AccountDto? Account, string? Error)> RegisterAsync(RegisterModel model)
    {
        var email = model.Email.Trim().ToLowerInvariant();
        if (await accountRepo.EmailExistsAsync(email))
            return (null, "Există deja un cont cu această adresă de email.");

        var account = new Account { Id = Guid.NewGuid(), Email = email, DisplayName = model.DisplayName.Trim() };
        account.PasswordHash = hasher.HashPassword(account, model.Password);
        await accountRepo.AddAsync(account);
        return (account.ToDto(), null);
    }

    public async Task<AccountDto?> ValidateCredentialsAsync(string email, string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var account = await accountRepo.GetByEmailAsync(normalized);
        if (account is null) return null;

        var result = hasher.VerifyHashedPassword(account, account.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash = hasher.HashPassword(account, password);
            await accountRepo.UpdateAsync(account);
        }
        return account.ToDto();
    }

    public async Task<AccountDto?> GetAsync(Guid accountId) =>
        (await accountRepo.GetByIdAsync(accountId))?.ToDto();

    public async Task<bool> ChangePasswordAsync(Guid accountId, string currentPassword, string newPassword)
    {
        var account = await accountRepo.GetByIdAsync(accountId);
        if (account is null) return false;
        if (hasher.VerifyHashedPassword(account, account.PasswordHash, currentPassword) == PasswordVerificationResult.Failed)
            return false;

        account.PasswordHash = hasher.HashPassword(account, newPassword);
        await accountRepo.UpdateAsync(account);
        return true;
    }

    public async Task<bool> DeleteAccountAsync(Guid accountId)
    {
        var account = await accountRepo.GetByIdAsync(accountId);
        if (account is null) return false;
        await accountRepo.DeleteAsync(account);
        return true;
    }
}

/// <summary>Operații de interogare și administrare pentru profilurile unui cont.</summary>
public class ProfileService(
    IProfileRepository profileRepo,
    IAccountRepository accountRepo,
    IWeightEntryRepository weightRepo,
    IMealEntryRepository mealRepo,
    INutritionCalculator calculator) : IProfileQueryService, IProfileCommandService
{
    public async Task<IReadOnlyList<ProfileDto>> GetProfilesAsync(Guid accountId) =>
        (await profileRepo.GetByAccountAsync(accountId)).Select(p => p.ToDto()).ToList();

    public async Task<ProfileDto?> GetAsync(Guid accountId, Guid profileId) =>
        (await profileRepo.GetByIdAsync(accountId, profileId))?.ToDto();

    public async Task<IReadOnlyList<ProfileCardModel>> GetProfileCardsAsync(Guid accountId, Guid? activeProfileId)
    {
        var profiles = await GetProfilesAsync(accountId);
        var cards = new List<ProfileCardModel>(profiles.Count);
        foreach (var p in profiles)
        {
            var loggedDays = await mealRepo.CountDistinctDaysAsync(p.Id);
            cards.Add(new ProfileCardModel(p, calculator.Calculate(p), p.Id == activeProfileId, loggedDays));
        }
        return cards;
    }

    public async Task<ProfileFormModel> GetCreateFormModelAsync(Guid accountId)
    {
        var existing = await profileRepo.GetByAccountAsync(accountId);
        if (existing.Count > 0) return new ProfileFormModel();
        var account = await accountRepo.GetByIdAsync(accountId);
        return new ProfileFormModel
        {
            Name = account?.DisplayName ?? "",
            Email = account?.Email
        };
    }

    public async Task<ProfileFormModel?> GetEditFormModelAsync(Guid accountId, Guid profileId)
    {
        var profile = await GetAsync(accountId, profileId);
        return profile is null ? null : ProfileFormModel.FromDto(profile);
    }

    public async Task<ProfileDto> CreateAsync(Guid accountId, ProfileFormModel model)
    {
        var profile = new Profile { Id = Guid.NewGuid(), AccountId = accountId };
        model.ApplyTo(profile);
        await profileRepo.AddAsync(profile);

        await weightRepo.AddAsync(new WeightEntry
        {
            Id = Guid.NewGuid(),
            ProfileId = profile.Id,
            Date = DateOnly.FromDateTime(DateTime.Today),
            WeightKg = model.WeightKg,
            Note = "Greutate inițială"
        });
        return profile.ToDto();
    }

    public async Task<ProfileDto?> UpdateAsync(Guid accountId, ProfileFormModel model)
    {
        if (model.Id is not { } id) return null;
        var profile = await profileRepo.GetByIdAsync(accountId, id);
        if (profile is null) return null;

        var weightChanged = Math.Abs(profile.WeightKg - model.WeightKg) > 0.01;
        model.ApplyTo(profile);
        await profileRepo.UpdateAsync(profile);

        if (weightChanged)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var entry = await weightRepo.GetByDateAsync(id, today);
            if (entry is null)
            {
                await weightRepo.AddAsync(new WeightEntry { Id = Guid.NewGuid(), ProfileId = id, Date = today, WeightKg = model.WeightKg });
            }
            else
            {
                entry.WeightKg = model.WeightKg;
                await weightRepo.UpdateAsync(entry);
            }
        }
        return profile.ToDto();
    }

    public async Task<ProfileDeleteResult> DeleteWithFallbackAsync(Guid accountId, Guid profileId, Guid? currentProfileId)
    {
        var all = await profileRepo.GetByAccountAsync(accountId);
        if (all.Count <= 1)
            return new ProfileDeleteResult(false, "Nu poți șterge singurul profil din cont.", null);

        var target = all.FirstOrDefault(p => p.Id == profileId);
        if (target is null)
            return new ProfileDeleteResult(false, "Profilul nu a fost găsit.", null);

        await profileRepo.DeleteAsync(target);
        var fallbackId = currentProfileId == profileId
            ? all.First(p => p.Id != profileId).Id
            : (Guid?)null;

        return new ProfileDeleteResult(true, "Profilul a fost șters.", fallbackId);
    }
}
