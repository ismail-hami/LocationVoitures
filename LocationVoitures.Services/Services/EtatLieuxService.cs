using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services;

public class EtatLieuxService(AppDbContext db)
{
    // Returns an error message, or null on success
    public async Task<string?> EnregistrerAsync(int id, int km, int carburant, string? dommages)
    {
        var r = await db.Reservations.Include(r => r.Vehicule)
            .Include(r => r.Contrat).FirstOrDefaultAsync(r => r.Id == id);

        if (r is null || r.Statut is not (StatutReservation.Confirmee or StatutReservation.EnCours))
            return "Réservation non valide.";

        var depart = r.Statut == StatutReservation.Confirmee;
        if (depart && r.DateDebut > DateOnly.FromDateTime(DateTime.Today))
            return "La location n'a pas encore commencé.";
        if (km < r.Vehicule!.Kilometrage) return "Kilométrage inférieur à celui du véhicule.";
        if (carburant is < 0 or > 100) return "Carburant : entre 0 et 100 %.";

        r.Contrat ??= new Contrat { DateGeneration = DateTime.Now };
        r.Contrat.EtatsDesLieux.Add(new EtatDesLieux
        {
            Type = depart ? TypeEtat.Depart : TypeEtat.Retour,
            Date = DateTime.Now,
            Kilometrage = km,
            NiveauCarburant = carburant,
            Dommages = dommages
        });
        r.Vehicule.Kilometrage = km;
        r.Statut = depart ? StatutReservation.EnCours : StatutReservation.Terminee;
        await db.SaveChangesAsync();
        return null;
    }
}