using LocationVoitures.Data;

namespace LocationVoitures.Web.Models;

public class RechercheViewModel
{
    public DateOnly Debut { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
    public DateOnly Fin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(4));
    public string? Ville { get; set; }
    public string? Marque { get; set; }
    public int? CategorieId { get; set; }
    public decimal? PrixMax { get; set; }
    public Carburant? Carburant { get; set; }
    public BoiteVitesses? Boite { get; set; }
    public int Page { get; set; } = 1;
    public List<Vehicule> Resultats { get; set; } = [];
}