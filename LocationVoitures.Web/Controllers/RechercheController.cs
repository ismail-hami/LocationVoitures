using LocationVoitures.Services;
using LocationVoitures.Services.DTOs;
using LocationVoitures.Services.Services;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LocationVoitures.Web.Controllers;

public class RechercheController(RechercheService service, CategorieService categories) : Controller
{
    private static bool DatesValides(DateOnly debut, DateOnly fin) =>
        debut >= DateOnly.FromDateTime(DateTime.Today) && fin > debut;

    public async Task<IActionResult> Index(RechercheViewModel m)
    {
        ViewBag.Categories = new SelectList(await categories.GetAllAsync(), "Id", "Libelle");
        m.Page = Math.Clamp(m.Page, 1, 1000);

        if (!DatesValides(m.Debut, m.Fin))
            ModelState.AddModelError("", "Choisissez des dates valides.");

        if (ModelState.IsValid)
            m.Resultats = await service.ChercherAsync(new RechercheDto(m.Debut, m.Fin, m.Ville,
                m.Marque, m.CategorieId, m.PrixMax, m.Carburant, m.Boite), m.Page);
        return View(m);
    }

    public async Task<IActionResult> Details(int id, DateOnly debut, DateOnly fin,
        [FromServices] TarifService tarifs)
    {
        if (!DatesValides(debut, fin)) return RedirectToAction(nameof(Index));

        var v = await service.FicheAsync(id, debut, fin);
        if (v is null) return NotFound();

        ViewBag.Jours = fin.DayNumber - debut.DayNumber;
        ViewBag.Total = await tarifs.CalculerAsync(v, debut, fin);
        return View(v);
    }
}