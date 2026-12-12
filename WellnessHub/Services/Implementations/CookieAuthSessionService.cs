using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WellnessHub.Infrastructure;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Services.Implementations;

/// <summary>Gestionează sesiunea de autentificare prin cookie și profilul activ.</summary>
public class CookieAuthSessionService(IHttpContextAccessor httpContextAccessor, IProfileQueryService profiles)
    : IAuthSessionService
{
    public async Task SignInAsync(AccountDto account, Guid? profileId, bool rememberMe = true)
    {
        var context = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext indisponibil.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, account.DisplayName),
            new(ClaimTypes.Email, account.Email),
            new(AppClaims.AccountId, account.Id.ToString())
        };
        if (profileId is { } pid) claims.Add(new(AppClaims.ProfileId, pid.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = rememberMe });
    }

    public async Task SignOutAsync()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is not null)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    public async Task<ProfileDto?> GetActiveProfileAsync(Guid accountId, Guid? currentProfileId)
    {
        if (currentProfileId is { } pid)
        {
            var active = await profiles.GetAsync(accountId, pid);
            if (active is not null) return active;
        }
        var all = await profiles.GetProfilesAsync(accountId);
        return all.FirstOrDefault();
    }
}
