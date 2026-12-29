using Microsoft.AspNetCore.Identity;

namespace LocationVoitures.Data;

public enum StatutReservation { EnAttente, Confirmee, EnCours, Terminee, Annulee }
public enum StatutVehicule { EnService, EnMaintenance, HorsService }
public enum TypeTarif { Saison, Weekend, Promotion }
public enum TypeEtat { Depart, Retour }
public enum Carburant { Essence, Diesel, Hybride, Electrique }
public enum BoiteVitesses { Manuelle, Automatique }

public class Utilisateur : IdentityUser<int>
{
    public string Nom { get; set; } = "";
}

public class Client : Utilisateur
{
    public string Cin { get; set; } = "";
    public string NumeroPermis { get; set; } = "";
    public DateOnly DateObtentionPermis { get; set; }
    public string? FichierCin { get; set; }
    public string? FichierPermis { get; set; }
    public List<Reservation> Reservations { get; set; } = [];
}

public class Agent : Utilisateur { }
public class Administrateur : Utilisateur { }

public class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = "";
    public decimal TarifJournalierBase { get; set; }
    public List<Vehicule> Vehicules { get; set; } = [];
    public List<Tarif> Tarifs { get; set; } = [];
}

public class Vehicule
{
    public int Id { get; set; }
    public string Immatriculation { get; set; } = "";
    public string Marque { get; set; } = "";
    public string Modele { get; set; } = "";
    public int Annee { get; set; }
    public string Ville { get; set; } = "";
    public Carburant Carburant { get; set; }
    public BoiteVitesses Boite { get; set; }
    public int Places { get; set; }
    public int Kilometrage { get; set; }
    public StatutVehicule Statut { get; set; }
    public DateOnly DateExpirationAssurance { get; set; } = new(2027, 12, 31);
    public decimal PrixJournalier { get; set; }
    public List<string> Photos { get; set; } = [];
    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
    public List<Reservation> Reservations { get; set; } = [];
}

public class Tarif
{
    public int Id { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public decimal Prix { get; set; }
    public TypeTarif Type { get; set; }
    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
}

public class Reservation
{
    public int Id { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public decimal PrixTotal { get; set; }
    public StatutReservation Statut { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int VehiculeId { get; set; }
    public Vehicule? Vehicule { get; set; }
    public Contrat? Contrat { get; set; }
    public Facture? Facture { get; set; }
}

public class Contrat
{
    public int Id { get; set; }
    public DateTime DateGeneration { get; set; }
    public string FichierPdf { get; set; } = "";
    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }
    public List<EtatDesLieux> EtatsDesLieux { get; set; } = [];
}

public class Facture
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateTime DateEmission { get; set; }
    public decimal Montant { get; set; }
    public string FichierPdf { get; set; } = "";
    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }
}

public class EtatDesLieux
{
    public int Id { get; set; }
    public TypeEtat Type { get; set; }
    public DateTime Date { get; set; }
    public int Kilometrage { get; set; }
    public int NiveauCarburant { get; set; }
    public string? Dommages { get; set; }
    public List<string> Photos { get; set; } = [];
    public int ContratId { get; set; }
    public Contrat? Contrat { get; set; }
}