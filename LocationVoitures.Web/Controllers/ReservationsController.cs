using System.Security.Claims;
using LocationVoitures.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[Authorize(Roles = "Client")]
public class ReservationsController(ReservationService service) : Controller
{
    private int ClientId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index() => View(await service.HistoriqueAsync(ClientId));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserver(int vehiculeId, DateOnly debut, DateOnly fin)
    {
        var erreur = await service.ReserverAsync(ClientId, vehiculeId, debut, fin);
        TempData["Message"] = erreur ?? "Réservation enregistrée, en attente de confirmation.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        await service.AnnulerAsync(id, ClientId);
        return RedirectToAction(nameof(Index));
    }
}