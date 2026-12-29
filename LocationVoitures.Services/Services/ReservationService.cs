using System.Data;
using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services;

public class ReservationService(AppDbContext db, TarifService tarifs)
{
    // Returns an error message, or null if the booking succeeds
    public async Task<string?> ReserverAsync(int clientId, int vehiculeId, DateOnly debut, DateOnly fin,
    StatutReservation statut = StatutReservation.EnAttente)
    {
        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);
        if (debut < aujourdhui || fin <= debut) return "Dates invalides.";

        var client = await db.Clients.FindAsync(clientId);
        if (client is null || client.DateObtentionPermis > aujourdhui.AddYears(-2))
            return "Votre permis doit avoir au moins 2 ans.";

        // Prevents two people from booking the same car at the same time
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var vehicule = await db.Vehicules.Include(v => v.Categorie)
            .FirstOrDefaultAsync(v => v.Id == vehiculeId);

        if (vehicule is null || vehicule.Statut != StatutVehicule.EnService
            || vehicule.DateExpirationAssurance < fin)
            return "Ce véhicule n'est pas réservable.";

        if (await db.Reservations.AnyAsync(r => r.VehiculeId == vehiculeId
                && r.Statut != StatutReservation.Annulee
                && r.DateDebut < fin && debut < r.DateFin))
            return "Ce véhicule est déjà réservé pour ces dates.";

        db.Reservations.Add(new Reservation
        {
            ClientId = clientId,
            VehiculeId = vehiculeId,
            DateDebut = debut,
            DateFin = fin,
            PrixTotal = await tarifs.CalculerAsync(vehicule, debut, fin),
            Statut = statut
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return null;
    }

    public Task<List<Reservation>> HistoriqueAsync(int clientId) =>
        db.Reservations.AsNoTracking().Include(r => r.Vehicule)
          .Where(r => r.ClientId == clientId)
          .OrderByDescending(r => r.DateDebut).ToListAsync();

    public async Task AnnulerAsync(int id, int clientId)
    {
        var r = await db.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.ClientId == clientId);
        if (r is null || r.DateDebut <= DateOnly.FromDateTime(DateTime.Today)
            || r.Statut is not (StatutReservation.EnAttente or StatutReservation.Confirmee)) return;

        r.Statut = StatutReservation.Annulee;
        await db.SaveChangesAsync();
    }
    public Task<List<Reservation>> ToutesAsync() =>
    db.Reservations.AsNoTracking().Include(r => r.Vehicule).Include(r => r.Client)
      .OrderByDescending(r => r.DateDebut).ToListAsync();

    public async Task DeciderAsync(int id, bool accepter)
    {
        var r = await db.Reservations.FindAsync(id);
        if (r is null || r.Statut != StatutReservation.EnAttente) return;
        r.Statut = accepter ? StatutReservation.Confirmee : StatutReservation.Annulee;
        await db.SaveChangesAsync();
    }
}