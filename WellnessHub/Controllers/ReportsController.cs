using Microsoft.AspNetCore.Mvc;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class ReportsController(
    IAuthSessionService session,
    IReportService reports,
    INotificationReader notificationReader,
    INotificationWriter notificationWriter) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(string period = "day")
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        var today = DateOnly.FromDateTime(DateTime.Today);
        return View(await reports.BuildAsync(profile, period, today));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SendEmail(string period = "day")
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        var result = await reports.SendAsync(profile, period, DateOnly.FromDateTime(DateTime.Today));
        if (result.Success) FlashSuccess(result.Message);
        else FlashWarning(result.Message);
        return RedirectToAction(nameof(Index), new { period });
    }

    [HttpGet]
    public async Task<IActionResult> Notifications()
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        return View(await notificationReader.GetAsync(profile.Id));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await notificationWriter.MarkReadAsync(profile.Id, id);
        return RedirectToAction(nameof(Notifications));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await notificationWriter.MarkAllReadAsync(profile.Id);
        return RedirectToAction(nameof(Notifications));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearNotifications()
    {
        var profile = await session.GetActiveProfileAsync(CurrentAccountId, CurrentProfileId);
        if (profile is null) return RedirectToAction("Create", "Profile");
        await notificationWriter.ClearAsync(profile.Id);
        FlashSuccess("Notificările au fost șterse.");
        return RedirectToAction(nameof(Notifications));
    }
}
