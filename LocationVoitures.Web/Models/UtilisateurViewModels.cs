using System.ComponentModel.DataAnnotations;

namespace LocationVoitures.Web.Models;

public record UtilisateurLigne(int Id, string Nom, string Email, string Roles, bool Desactive);

public class NouvelUtilisateurViewModel
{
    [Required] public string Nom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = "Agent";
}