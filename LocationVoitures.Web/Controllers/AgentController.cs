using LocationVoitures.Data;
using LocationVoitures.Services;
using LocationVoitures.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Agent,Admin")]
public class AgentController(ReservationService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await service.ToutesAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decider(int id, bool accepter)
    {
        await service.DeciderAsync(id, accepter);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EtatLieux(int id, int km, int carburant, string? dommages,
        [FromServices] EtatLieuxService etats)
    {
        TempData["Erreur"] = await etats.EnregistrerAsync(id, km, carburant, dommages);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Calendrier([FromServices] VehiculeService vehicules)
    {
        ViewBag.Vehicules = await vehicules.GetAllAsync();
        return View(await service.ToutesAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Comptoir([FromServices] VehiculeService vehicules,
        [FromServices] UserManager<Utilisateur> userManager)
    {
        var clients = await userManager.Users.OfType<Client>().OrderBy(c => c.Email).ToListAsync();
        ViewBag.Clients = new SelectList(clients, "Id", "Email");
        ViewBag.Vehicules = new SelectList((await vehicules.GetAllAsync())
            .Select(v => new { v.Id, Nom = $"{v.Marque} {v.Modele} ({v.Immatriculation})" }), "Id", "Nom");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Comptoir(int clientId, int vehiculeId, DateOnly debut, DateOnly fin)
    {
        var erreur = await service.ReserverAsync(clientId, vehiculeId, debut, fin,
            StatutReservation.Confirmee);
        TempData["Erreur"] = erreur;
        return RedirectToAction(erreur is null ? nameof(Index) : nameof(Comptoir));
    }

    [HttpGet]
    public async Task<IActionResult> Piece(int id, bool permis,
    [FromServices] UserManager<Utilisateur> userManager, [FromServices] IWebHostEnvironment env)
    {
        var c = await userManager.FindByIdAsync(id.ToString()) as Client;
        var nom = permis ? c?.FichierPermis : c?.FichierCin;
        var chemin = nom is null ? null : Path.Combine(env.ContentRootPath, "PiecesIdentite", nom);

        if (chemin is null || !System.IO.File.Exists(chemin))
        {
            var document = permis ? "du permis" : "de la CIN";
            TempData["Erreur"] = $"Le client n'a pas encore téléversé la copie {document}.";
            return RedirectToAction(nameof(Index));
        }

        new FileExtensionContentTypeProvider().TryGetContentType(chemin, out var type);
        return PhysicalFile(chemin, type ?? "application/octet-stream");
    }
}