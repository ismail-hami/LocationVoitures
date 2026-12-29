using System.Security.Claims;
using LocationVoitures.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[Authorize]
public class DocumentsController(DocumentService service) : Controller
{
    public async Task<IActionResult> Telecharger(int id, bool facture)
    {
        int? clientId = User.IsInRole("Agent") || User.IsInRole("Admin")
            ? null : int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var pdf = await service.GenererAsync(id, clientId, facture);
        if (pdf is null) return NotFound();
        return File(pdf, "application/pdf", facture ? $"facture-{id}.pdf" : $"contrat-{id}.pdf");
    }
}