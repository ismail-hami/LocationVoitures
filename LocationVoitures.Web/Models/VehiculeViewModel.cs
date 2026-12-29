using System.ComponentModel.DataAnnotations;
using LocationVoitures.Data;

namespace LocationVoitures.Web.Models;

public class VehiculeViewModel
{
    public int Id { get; set; }
    [Required] public string Immatriculation { get; set; } = "";
    [Required] public string Marque { get; set; } = "";
    [Required, Display(Name = "Modèle")] public string Modele { get; set; } = "";
    [Range(1990, 2030), Display(Name = "Année")] public int Annee { get; set; } = 2025;
    [Required] public string Ville { get; set; } = "";
    public Carburant Carburant { get; set; }
    [Display(Name = "Boîte")] public BoiteVitesses Boite { get; set; }
    [Range(2, 9)] public int Places { get; set; } = 5;
    [Range(0, 1000000), Display(Name = "Kilométrage")] public int Kilometrage { get; set; }
    public StatutVehicule Statut { get; set; }
    [Required, Display(Name = "Fin d'assurance")] public DateOnly? DateExpirationAssurance { get; set; } = new DateOnly(2027, 12, 31);
    [Range(1, 100000), Display(Name = "Prix par jour (MAD)")] public decimal PrixJournalier { get; set; }
    public IFormFile? Photo { get; set; }
}