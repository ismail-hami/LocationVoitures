using System.ComponentModel.DataAnnotations;

namespace LocationVoitures.Web.Models;

public class RegisterViewModel
{
    [Required] public string Nom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, Phone, Display(Name = "Téléphone")] public string Telephone { get; set; } = "";
    [Required, Display(Name = "CIN")] public string Cin { get; set; } = "";
    [Required, Display(Name = "Numéro de permis")] public string NumeroPermis { get; set; } = "";
    [Required, Display(Name = "Date d'obtention du permis")] public DateOnly? DateObtentionPermis { get; set; }
    [Required, DataType(DataType.Password), Display(Name = "Mot de passe")] public string Password { get; set; } = "";
    [DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirmation")] public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password), Display(Name = "Mot de passe")] public string Password { get; set; } = "";
}