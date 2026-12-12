using Microsoft.AspNetCore.Mvc;
using WellnessHub.Infrastructure;
using WellnessHub.Models;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class DiaryController(
    IAuthSessionService session,
    IDiaryQueryService diaryQueries,
    IMealLogService mealLogs,
    IExerciseLogService exerciseLogs,
    IWaterLogService waterLogs) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        var day = date ?? DateOnly.FromDateTime(DateTime.Today);
        return View(await diaryQueries.GetDayAsync(profile, day));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMeal(AddMealModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        if (!ModelState.IsValid)
        {
            FlashError("Selectați un aliment și un gramaj valid.");
            return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
        }

        var entry = await mealLogs.AddMealAsync(profile, model);
        if (entry is null) FlashError("Alimentul nu a fost găsit.");
        else FlashSuccess($"Adăugat în {model.MealType.ToDisplay()} ({entry.Calories:0} kcal).");

        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddManualMeal(AddManualMealModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        if (!ModelState.IsValid)
        {
            FlashError("Completați numele produsului, gramajul și caloriile.");
            return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
        }

        var entry = await mealLogs.AddManualMealAsync(profile, model);
        FlashSuccess($"„{model.Name}” adăugat în jurnal și salvat în catalogul personal ({entry.Calories:0} kcal).");
        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMealGrams(Guid id, double grams, DateOnly date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        if (await mealLogs.UpdateMealGramsAsync(profile.Id, id, grams))
            FlashSuccess("Cantitatea a fost actualizată.");
        else
            FlashError("Gramaj invalid.");

        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMeal(Guid id, DateOnly date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await mealLogs.DeleteMealAsync(profile.Id, id);
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExercise(AddExerciseModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");

        if (!ModelState.IsValid)
        {
            FlashError("Selectați activitatea și durata.");
            return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
        }

        var entry = await exerciseLogs.AddExerciseAsync(profile, model);
        if (entry is not null) FlashSuccess($"Activitate adăugată: -{entry.CaloriesBurned:0} kcal.");
        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExercise(Guid id, DateOnly date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await exerciseLogs.DeleteExerciseAsync(profile.Id, id);
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddWater(DateOnly date, int amountMl, string? returnUrl)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await waterLogs.AddWaterAsync(profile, date, amountMl);
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UndoWater(DateOnly date)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await waterLogs.UndoLastWaterAsync(profile.Id, date);
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CopyMeals(CopyMealsModel model)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        var count = await mealLogs.CopyMealsAsync(profile, model);
        FlashSuccess(count > 0 ? $"S-au copiat {count} intrări." : "Nu existau alimente în ziua sursă.");
        return RedirectToAction(nameof(Index), new { date = model.ToDate.ToString("yyyy-MM-dd") });
    }
}
