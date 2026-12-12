using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WellnessHub.Controllers;

/// <summary>
/// Pagini legale obligatorii (accesibile si fara autentificare):
/// Confidentialitate (GDPR), Termeni si conditii (+ disclaimer medical), Politica de cookies, Politica de retur.
/// </summary>
[AllowAnonymous]
public class LegalController : Controller
{
    [HttpGet]
    public IActionResult Privacy() => View();

    [HttpGet]
    public IActionResult Terms() => View();

    [HttpGet]
    public IActionResult Cookies() => View();

    [HttpGet]
    public IActionResult Refunds() => View();
}
