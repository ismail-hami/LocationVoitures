using System.ComponentModel.DataAnnotations;

namespace LocationVoitures.Web.Models;

public class ProfilViewModel
{
    [Required] public string Nom { get; set; } = "";
    [Required, Phone, Display(Name = "Téléphone")] public string Telephone { get; set; } = "";
    [Required, Display(Name = "CIN")] public string Cin { get; set; } = "";
    [Required, Display(Name = "Numéro de permis")] public string NumeroPermis { get; set; } = "";
    [Required, Display(Name = "Date d'obtention du permis")] public DateOnly? DateObtentionPermis { get; set; }
    [Display(Name = "Copie de la CIN")] public IFormFile? PieceCin { get; set; }
    [Display(Name = "Copie du permis")] public IFormFile? PiecePermis { get; set; }
}