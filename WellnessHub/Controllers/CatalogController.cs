using Microsoft.AspNetCore.Mvc;
using WellnessHub.Models;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class CatalogController(
    IFoodQueryService foodQueries,
    IFoodCommandService foodCommands,
    IExerciseQueryService exerciseQueries,
    IExerciseCommandService exerciseCommands) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Foods(string? q, string? category, bool onlyCustom = false, string sort = "name", int page = 1) =>
        View(await foodQueries.GetIndexAsync(CurrentAccountId, q, category, onlyCustom, sort, page, 24));

    [HttpGet]
    public async Task<IActionResult> QuickSearch(string q) =>
        Json(await foodQueries.QuickSearchAsync(CurrentAccountId, q, 12));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFood(FoodFormModel model)
    {
        if (!ModelState.IsValid)
        {
            FlashError("Verificați câmpurile alimentului.");
            return RedirectToAction(nameof(Foods));
        }
        var food = await foodCommands.CreateCustomAsync(CurrentAccountId, model);
        FlashSuccess($"Alimentul „{food.Name}” a fost adăugat în catalog.");
        return RedirectToAction(nameof(Foods), new { onlyCustom = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFood(Guid id, FoodFormModel model)
    {
        if (!ModelState.IsValid)
        {
            FlashError("Verificați câmpurile alimentului.");
            return RedirectToAction(nameof(Foods), new { onlyCustom = true });
        }
        var (ok, message) = await foodCommands.UpdateCustomAsync(CurrentAccountId, id, model);
        if (ok) FlashSuccess(message);
        else FlashWarning(message);
        return RedirectToAction(nameof(Foods), new { onlyCustom = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFood(Guid id)
    {
        var (ok, message) = await foodCommands.DeleteCustomAsync(CurrentAccountId, id);
        if (ok) FlashSuccess(message);
        else FlashWarning(message);
        return RedirectToAction(nameof(Foods));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportFoods(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            FlashError("Selectați un fișier CSV sau TXT.");
            return RedirectToAction(nameof(Foods));
        }
        await using var stream = file.OpenReadStream();
        var count = await foodCommands.ImportCsvAsync(CurrentAccountId, stream);
        FlashSuccess($"Au fost importate {count} alimente noi.");
        return RedirectToAction(nameof(Foods), new { onlyCustom = true });
    }

    [HttpGet]
    public async Task<IActionResult> Exercises() =>
        View(await exerciseQueries.GetAllAsync(CurrentAccountId));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExercise(ExerciseFormModel model)
    {
        if (!ModelState.IsValid)
        {
            FlashError("Verificați datele activității.");
            return RedirectToAction(nameof(Exercises));
        }
        var ex = await exerciseCommands.CreateCustomAsync(CurrentAccountId, model);
        FlashSuccess($"Activitatea „{ex.Name}” (MET {ex.Met}) a fost adăugată.");
        return RedirectToAction(nameof(Exercises));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateExercise(Guid id, ExerciseFormModel model)
    {
        if (!ModelState.IsValid)
        {
            FlashError("Verificați datele activității.");
            return RedirectToAction(nameof(Exercises));
        }
        var (ok, message) = await exerciseCommands.UpdateCustomAsync(CurrentAccountId, id, model);
        if (ok) FlashSuccess(message);
        else FlashWarning(message);
        return RedirectToAction(nameof(Exercises));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExercise(Guid id)
    {
        var (ok, message) = await exerciseCommands.DeleteCustomAsync(CurrentAccountId, id);
        if (ok) FlashSuccess(message);
        else FlashWarning(message);
        return RedirectToAction(nameof(Exercises));
    }
}
