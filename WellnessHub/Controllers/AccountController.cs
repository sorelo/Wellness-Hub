using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellnessHub.Models;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Controllers;

public class AccountController(
    IAccountService accounts,
    IProfileQueryService profiles,
    IAuthSessionService session) : BaseController
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var account = await accounts.ValidateCredentialsAsync(model.Email, model.Password);
        if (account is null)
        {
            ModelState.AddModelError(string.Empty, "Email sau parolă incorectă.");
            return View(model);
        }

        var list = await profiles.GetProfilesAsync(account.Id);
        var initialProfile = list.Count == 1 ? list[0].Id : (Guid?)null;
        await session.SignInAsync(account, initialProfile, model.RememberMe);

        if (list.Count == 0) return RedirectToAction("Create", "Profile");
        if (list.Count > 1) return RedirectToAction("Index", "Profile");
        return !string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
            ? Redirect(model.ReturnUrl)
            : RedirectToAction("Index", "Home");
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DemoLogin()
    {
        var account = await accounts.ValidateCredentialsAsync("demo@wellnesshub.ro", "Demo123!");
        if (account is null)
        {
            FlashError("Contul demonstrativ nu este disponibil.");
            return RedirectToAction(nameof(Login));
        }
        var list = await profiles.GetProfilesAsync(account.Id);
        await session.SignInAsync(account, list.FirstOrDefault()?.Id, rememberMe: false);
        FlashSuccess("Te-ai conectat în contul demonstrativ (demo@wellnesshub.ro).");
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new RegisterModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var (account, error) = await accounts.RegisterAsync(model);
        if (account is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Eroare la înregistrare.");
            return View(model);
        }

        await session.SignInAsync(account, null, rememberMe: true);
        FlashSuccess("Cont creat! Acum configurează primul profil.");
        return RedirectToAction("Create", "Profile");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await session.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Security() => View(new ChangePasswordModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Security(ChangePasswordModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var ok = await accounts.ChangePasswordAsync(CurrentAccountId, model.CurrentPassword, model.NewPassword);
        if (!ok)
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Parola curentă este incorectă.");
            return View(model);
        }
        FlashSuccess("Parola a fost actualizată.");
        return RedirectToAction(nameof(Security));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        await accounts.DeleteAccountAsync(CurrentAccountId);
        await session.SignOutAsync();
        TempData["Success"] = "Contul și toate datele asociate au fost șterse definitiv.";
        return RedirectToAction(nameof(Login));
    }
}
