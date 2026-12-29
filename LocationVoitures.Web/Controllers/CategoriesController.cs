using LocationVoitures.Services.Services;
using LocationVoitures.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Admin")]
public class CategoriesController(CategorieService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (id == 0) return View(new CategorieViewModel());
        var c = await service.GetAsync(id);
        if (c is null) return NotFound();
        return View(new CategorieViewModel { Id = c.Id, Libelle = c.Libelle, TarifJournalierBase = c.TarifJournalierBase });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategorieViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        await service.SaveAsync(m.Id, m.Libelle, m.TarifJournalierBase);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id))
            TempData["Erreur"] = "Cette catégorie contient des véhicules.";
        return RedirectToAction(nameof(Index));
    }
}