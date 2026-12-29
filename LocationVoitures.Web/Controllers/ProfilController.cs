using LocationVoitures.Data;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Client")]
public class ProfilController(UserManager<Utilisateur> users, IWebHostEnvironment env) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (await users.GetUserAsync(User) is not Client c) return NotFound();
        return View(new ProfilViewModel
        {
            Nom = c.Nom,
            Telephone = c.PhoneNumber ?? "",
            Cin = c.Cin,
            NumeroPermis = c.NumeroPermis,
            DateObtentionPermis = c.DateObtentionPermis
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfilViewModel m)
    {
        if (await users.GetUserAsync(User) is not Client c) return NotFound();

        Verifier(m.PieceCin, nameof(m.PieceCin));
        Verifier(m.PiecePermis, nameof(m.PiecePermis));
        if (!ModelState.IsValid) return View(m);

        c.Nom = m.Nom;
        c.PhoneNumber = m.Telephone;
        c.Cin = m.Cin;
        c.NumeroPermis = m.NumeroPermis;
        c.DateObtentionPermis = m.DateObtentionPermis!.Value;
        if (m.PieceCin != null) c.FichierCin = await EnregistrerAsync(m.PieceCin);
        if (m.PiecePermis != null) c.FichierPermis = await EnregistrerAsync(m.PiecePermis);

        await users.UpdateAsync(c);
        TempData["Message"] = "Profil mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    private void Verifier(IFormFile? f, string champ)
    {
        if (f is null) return;
        var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
        if (f.Length > 5_000_000 || ext is not (".jpg" or ".jpeg" or ".png" or ".pdf"))
            ModelState.AddModelError(champ, "JPG, PNG ou PDF de 5 Mo maximum.");
    }

    private async Task<string> EnregistrerAsync(IFormFile f)
    {
        var dossier = Path.Combine(env.ContentRootPath, "PiecesIdentite");
        Directory.CreateDirectory(dossier);
        var nom = $"{Guid.NewGuid()}{Path.GetExtension(f.FileName).ToLowerInvariant()}";
        await using var flux = System.IO.File.Create(Path.Combine(dossier, nom));
        await f.CopyToAsync(flux);
        return nom;
    }
}