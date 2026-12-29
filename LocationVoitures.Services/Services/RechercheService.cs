using LocationVoitures.Data;
using LocationVoitures.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services;

public class RechercheService(AppDbContext db)
{
    private IQueryable<Vehicule> Disponibles(DateOnly debut, DateOnly fin) =>
        db.Vehicules.AsNoTracking().Include(v => v.Categorie)
          .Where(v => v.Statut == StatutVehicule.EnService
              && v.DateExpirationAssurance >= fin
              && !v.Reservations.Any(r => r.Statut != StatutReservation.Annulee
                  && r.DateDebut < fin && debut < r.DateFin));

    public Task<List<Vehicule>> ChercherAsync(RechercheDto d, int page)
    {
        var q = Disponibles(d.Debut, d.Fin);
        if (!string.IsNullOrWhiteSpace(d.Ville)) q = q.Where(v => v.Ville.Contains(d.Ville));
        if (!string.IsNullOrWhiteSpace(d.Marque)) q = q.Where(v => v.Marque.Contains(d.Marque));
        if (d.CategorieId != null) q = q.Where(v => v.CategorieId == d.CategorieId);
        if (d.PrixMax != null) q = q.Where(v => v.Categorie!.TarifJournalierBase <= d.PrixMax);
        if (d.Carburant != null) q = q.Where(v => v.Carburant == d.Carburant);
        if (d.Boite != null) q = q.Where(v => v.Boite == d.Boite);

        return q.OrderBy(v => v.Categorie!.TarifJournalierBase).ThenBy(v => v.Id)
                .Skip((page - 1) * 9).Take(9).ToListAsync();
    }

    public Task<Vehicule?> FicheAsync(int id, DateOnly debut, DateOnly fin) =>
        Disponibles(debut, fin).FirstOrDefaultAsync(v => v.Id == id);
}