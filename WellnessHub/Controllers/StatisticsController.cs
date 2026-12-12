using Microsoft.AspNetCore.Mvc;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class StatisticsController(IAuthSessionService session, IStatisticsService statistics) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(int days = 14)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        if (days is not (7 or 14 or 30 or 90)) days = 14;
        return View(await statistics.GetStatisticsAsync(profile, days));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(int days = 30)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        var today = DateOnly.FromDateTime(DateTime.Today);
        var bytes = await statistics.ExportCsvAsync(profile, today.AddDays(-days + 1), today);
        return File(bytes, "text/csv; charset=utf-8", $"wellnesshub-{profile.Name.Replace(' ', '_')}-{today:yyyyMMdd}.csv");
    }
}
