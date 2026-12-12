using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellnessHub.Infrastructure;

namespace WellnessHub.Controllers;

/// <summary>Clasă de bază pentru controlerele autentificate.</summary>
[Authorize]
public abstract class BaseController : Controller
{
    protected Guid CurrentAccountId => User.GetAccountId()
        ?? throw new UnauthorizedAccessException("Cont neautentificat.");

    protected Guid? CurrentProfileId => User.GetProfileId();

    protected void FlashSuccess(string message) => TempData["Success"] = message;
    protected void FlashWarning(string message) => TempData["Warning"] = message;
    protected void FlashError(string message) => TempData["Error"] = message;
}
