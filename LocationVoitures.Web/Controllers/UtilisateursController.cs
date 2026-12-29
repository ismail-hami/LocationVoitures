using LocationVoitures.Data;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UtilisateursController(UserManager<Utilisateur> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lignes = new List<UtilisateurLigne>();
        foreach (var u in await users.Users.OrderBy(u => u.Nom).ToListAsync())
            lignes.Add(new(u.Id, u.Nom, u.Email!, string.Join(", ", await users.GetRolesAsync(u)),
                u.LockoutEnd > DateTimeOffset.UtcNow));
        return View(lignes);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(NouvelUtilisateurViewModel m)
    {
        if (!ModelState.IsValid || m.Role is not ("Agent" or "Admin"))
        {
            TempData["Erreur"] = "Formulaire invalide.";
            return RedirectToAction(nameof(Index));
        }

        Utilisateur u = m.Role == "Admin" ? new Administrateur() : new Agent();
        u.Nom = m.Nom;
        u.Email = m.Email;
        u.UserName = m.Email;

        var resultat = await users.CreateAsync(u, m.Password);
        if (resultat.Succeeded)
            await users.AddToRoleAsync(u, m.Role);
        else
            TempData["Erreur"] = string.Join(" ", resultat.Errors.Select(e => e.Description));

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Basculer(int id)
    {
        var u = await users.FindByIdAsync(id.ToString());
        if (u is null || users.GetUserId(User) == id.ToString())
            return RedirectToAction(nameof(Index));

        var desactive = u.LockoutEnd > DateTimeOffset.UtcNow;
        await users.SetLockoutEnabledAsync(u, true);
        await users.SetLockoutEndDateAsync(u, desactive ? null : DateTimeOffset.MaxValue);
        await users.UpdateSecurityStampAsync(u); // ends their open session at the next check
        return RedirectToAction(nameof(Index));
    }
}