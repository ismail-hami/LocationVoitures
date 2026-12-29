using LocationVoitures.Data;
using LocationVoitures.Services;
using LocationVoitures.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Admin")]
public class TarifsController(TarifService service, CategorieService categories) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = new SelectList(await categories.GetAllAsync(), "Id", "Libelle");
        return View(await service.GetAllAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajouter(Tarif t)
    {
        if (ModelState.IsValid && t.CategorieId > 0 && t.DateFin >= t.DateDebut && t.Prix is >= -90 and <= 200)
            await service.AjouterAsync(t);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Supprimer(int id)
    {
        await service.SupprimerAsync(id);
        return RedirectToAction(nameof(Index));
    }
}