using Microsoft.AspNetCore.Mvc;
using WellnessHub.Models;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class ProfileController(
    IProfileQueryService profileQueries,
    IProfileCommandService profileCommands,
    IAccountService accounts,
    IAuthSessionService session) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cards = await profileQueries.GetProfileCardsAsync(CurrentAccountId, CurrentProfileId);
        if (cards.Count == 0) return RedirectToAction(nameof(Create));
        return View(cards);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Select(Guid id)
    {
        var profile = await profileQueries.GetAsync(CurrentAccountId, id);
        var account = await accounts.GetAsync(CurrentAccountId);
        if (profile is null || account is null) return RedirectToAction(nameof(Index));

        await session.SignInAsync(account, profile.Id);
        FlashSuccess($"Profil activ: {profile.Name}");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Create() =>
        View("Edit", await profileQueries.GetCreateFormModelAsync(CurrentAccountId));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProfileFormModel model)
    {
        if (!ModelState.IsValid) return View("Edit", model);
        var account = await accounts.GetAsync(CurrentAccountId);
        if (account is null) return RedirectToAction("Login", "Account");

        var profile = await profileCommands.CreateAsync(account.Id, model);
        await session.SignInAsync(account, profile.Id);
        FlashSuccess($"Profilul „{profile.Name}” a fost creat!");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid? id)
    {
        var targetId = id ?? CurrentProfileId;
        if (targetId is null) return RedirectToAction(nameof(Index));
        var form = await profileQueries.GetEditFormModelAsync(CurrentAccountId, targetId.Value);
        if (form is null) return RedirectToAction(nameof(Index));
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileFormModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var updated = await profileCommands.UpdateAsync(CurrentAccountId, model);
        if (updated is null) return RedirectToAction(nameof(Index));
        FlashSuccess($"Profilul „{updated.Name}” a fost actualizat. Țintele au fost recalculate.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await profileCommands.DeleteWithFallbackAsync(CurrentAccountId, id, CurrentProfileId);
        if (!result.Success)
        {
            FlashWarning(result.Message);
            return RedirectToAction(nameof(Index));
        }

        if (result.NewActiveProfileId is { } nextId)
        {
            var account = await accounts.GetAsync(CurrentAccountId);
            if (account is not null) await session.SignInAsync(account, nextId);
        }
        FlashSuccess(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
