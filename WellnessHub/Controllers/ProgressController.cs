using Microsoft.AspNetCore.Mvc;
using WellnessHub.Models;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class ProgressController(
    IAuthSessionService session,
    IProgressQueryService progressQueries,
    IWeightTrackingService weightTracking,
    IWellnessTrackingService wellnessTracking) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        var day = date ?? DateOnly.FromDateTime(DateTime.Today);
        return View(await progressQueries.GetProgressAsync(profile, day));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LogWeight(WeightLogModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        if (!ModelState.IsValid)
        {
            FlashError("Introduceți o greutate validă (30-300 kg).");
            return RedirectToAction(nameof(Index));
        }
        await weightTracking.LogWeightAsync(profile, model);
        FlashSuccess($"Cântărire salvată: {model.WeightKg:0.0} kg.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWeight(Guid id)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await weightTracking.DeleteWeightAsync(profile.Id, id);
        FlashSuccess("Cântărirea a fost ștearsă.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveWellness(WellnessFormModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        if (!ModelState.IsValid)
        {
            FlashError("Verificați valorile introduse în jurnalul de stare.");
            return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
        }
        await wellnessTracking.SaveWellnessAsync(profile, model);
        FlashSuccess("Jurnalul de stare și somn a fost salvat.");
        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWellness(Guid id)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await wellnessTracking.DeleteWellnessAsync(profile.Id, id);
        FlashSuccess("Înregistrarea de stare a fost ștearsă.");
        return RedirectToAction(nameof(Index));
    }
}
