using LocationVoitures.Data;
using LocationVoitures.Services;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

public class AccountController(UserManager<Utilisateur> users, SignInManager<Utilisateur> signIn) : Controller
{
    [HttpGet] public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var client = new Client
        {
            UserName = m.Email,
            Email = m.Email,
            PhoneNumber = m.Telephone,
            Nom = m.Nom,
            Cin = m.Cin,
            NumeroPermis = m.NumeroPermis,
            DateObtentionPermis = m.DateObtentionPermis!.Value
        };

        var result = await users.CreateAsync(client, m.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(m);
        }

        await users.AddToRoleAsync(client, "Client");
        await signIn.SignInAsync(client, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult Login() => View(new LoginViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m, string? returnUrl)
    {
        if (!ModelState.IsValid) return View(m);

        var result = await signIn.PasswordSignInAsync(m.Email, m.Password, false, lockoutOnFailure: true);
        if (result.Succeeded)
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");

        ModelState.AddModelError("", "Connexion impossible. Vérifiez vos identifiants.");
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => Content("Accès refusé.");
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EtatLieux(int id, int km, int carburant, string? dommages,
    [FromServices] EtatLieuxService etats)
    {
        TempData["Erreur"] = await etats.EnregistrerAsync(id, km, carburant, dommages);
        return RedirectToAction(nameof(Index));
    }
}