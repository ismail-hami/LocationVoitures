using System.ComponentModel.DataAnnotations;

namespace LocationVoitures.Web.Models;

public class CategorieViewModel
{
    public int Id { get; set; }
    [Required, Display(Name = "Libellé")] public string Libelle { get; set; } = "";
    [Range(1, 100000), Display(Name = "Tarif journalier (MAD)")] public decimal TarifJournalierBase { get; set; }
}