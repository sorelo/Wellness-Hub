using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class HomeController(IAuthSessionService session, IStatisticsService statistics) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        if (CurrentProfileId != profile.Id)
            return RedirectToAction("Index", "Profile");

        var today = DateOnly.FromDateTime(DateTime.Today);
        return View(await statistics.GetDashboardAsync(profile, today));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
