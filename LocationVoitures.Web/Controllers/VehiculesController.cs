using LocationVoitures.Data;
using LocationVoitures.Services;
using LocationVoitures.Services.Services;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Admin")]
public class VehiculesController(VehiculeService service, CategorieService categories,
    IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());

    // ---------- Add / edit ----------

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (id == 0) return View(new VehiculeViewModel());

        var v = await service.GetAsync(id);
        if (v is null) return NotFound();

        return View(new VehiculeViewModel
        {
            Id = v.Id,
            Immatriculation = v.Immatriculation,
            Marque = v.Marque,
            Modele = v.Modele,
            Annee = v.Annee,
            Ville = v.Ville,
            Carburant = v.Carburant,
            Boite = v.Boite,
            Places = v.Places,
            Kilometrage = v.Kilometrage,
            Statut = v.Statut,
            DateExpirationAssurance = v.DateExpirationAssurance,
            PrixJournalier = v.PrixJournalier
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VehiculeViewModel m,
        [FromServices] CatalogueVehiculeService catalogue)
    {
        var ext = Path.GetExtension(m.Photo?.FileName ?? "").ToLowerInvariant();
        if (m.Photo != null && (m.Photo.Length > 2_000_000 || ext is not (".jpg" or ".jpeg" or ".png" or ".webp")))
            ModelState.AddModelError("Photo", "Image JPG, PNG ou WEBP de 2 Mo maximum.");

        if (await service.ImmatriculationExisteAsync(m.Immatriculation, m.Id))
            ModelState.AddModelError("Immatriculation", "Cette immatriculation existe déjà.");

        if (!ModelState.IsValid) return View(m);

        string? photo = null;
        if (m.Photo != null)
        {
            var dossier = Path.Combine(env.WebRootPath, "uploads", "vehicules");
            Directory.CreateDirectory(dossier);
            var nom = $"{Guid.NewGuid()}{ext}";
            await using var flux = System.IO.File.Create(Path.Combine(dossier, nom));
            await m.Photo.CopyToAsync(flux);
            photo = $"/uploads/vehicules/{nom}";
        }

        var types = await catalogue.GetCategoriesAsync(m.Marque);
        var categorieId = await categories.GetOrCreateAsync(types.GetValueOrDefault(m.Modele, "Voiture"));

        await service.SaveAsync(new Vehicule
        {
            Id = m.Id,
            Immatriculation = m.Immatriculation,
            Marque = m.Marque,
            Modele = m.Modele,
            Annee = m.Annee,
            Ville = m.Ville,
            Carburant = m.Carburant,
            Boite = m.Boite,
            Places = m.Places,
            Kilometrage = m.Kilometrage,
            Statut = m.Statut,
            DateExpirationAssurance = m.DateExpirationAssurance!.Value,
            PrixJournalier = m.PrixJournalier,
            CategorieId = categorieId
        }, photo);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id))
            TempData["Erreur"] = "Ce véhicule a des réservations.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- External API ----------

    public async Task<IActionResult> Modeles(string marque, [FromServices] CatalogueVehiculeService catalogue)
        => Json(string.IsNullOrWhiteSpace(marque) ? [] : await catalogue.GetModelesAsync(marque));

    [HttpGet]
    public async Task<IActionResult> Importer(string? marque, [FromServices] CatalogueVehiculeService catalogue)
    {
        ViewBag.Marque = marque;
        List<string> noms = string.IsNullOrWhiteSpace(marque) ? []
            : (await catalogue.GetCategoriesAsync(marque)).Keys.Order().ToList();
        return View(noms);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Importer(string marque, string[] modeles, decimal prix,
        [FromServices] CatalogueVehiculeService catalogue)
    {
        if (string.IsNullOrWhiteSpace(marque) || prix <= 0)
            return RedirectToAction(nameof(Importer), new { marque });

        var types = await catalogue.GetCategoriesAsync(marque);
        var existants = await service.GetAllAsync();

        foreach (var modele in modeles.Distinct())
        {
            if (existants.Any(v => v.Marque.Equals(marque, StringComparison.OrdinalIgnoreCase)
                                && v.Modele.Equals(modele, StringComparison.OrdinalIgnoreCase)))
                continue;

            await service.SaveAsync(new Vehicule
            {
                Immatriculation = $"TEMP-{Guid.NewGuid():N}"[..13],
                Marque = marque,
                Modele = modele,
                PrixJournalier = prix,
                CategorieId = await categories.GetOrCreateAsync(types.GetValueOrDefault(modele, "Voiture")),
                Annee = DateTime.Today.Year,
                Places = 5,
                Ville = "Casablanca",
                Statut = StatutVehicule.EnService
            }, await catalogue.GetPhotoAsync(marque, modele));
        }
        return RedirectToAction(nameof(Index));
    }
}