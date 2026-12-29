using LocationVoitures.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Web.Controllers;

[ApiController, Route("api/vehicules")]
public class VehiculesApiController(VehiculeService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok((await service.GetAllAsync())
        .Select(v => new { v.Id, v.Marque, v.Modele, v.Ville, Categorie = v.Categorie?.Libelle }));
}