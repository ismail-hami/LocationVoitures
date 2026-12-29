using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services;

public class TarifService(AppDbContext db)
{
    public Task<List<Tarif>> GetAllAsync() =>
        db.Tarifs.AsNoTracking().Include(t => t.Categorie).OrderBy(t => t.DateDebut).ToListAsync();

    public async Task AjouterAsync(Tarif t) { db.Tarifs.Add(t); await db.SaveChangesAsync(); }

    public Task SupprimerAsync(int id) => db.Tarifs.Where(t => t.Id == id).ExecuteDeleteAsync();

    public async Task<decimal> CalculerAsync(Vehicule v, DateOnly debut, DateOnly fin)
    {
        var tarifs = await db.Tarifs.AsNoTracking()
            .Where(t => t.CategorieId == v.CategorieId).ToListAsync();
        return Calculer(v.PrixJournalier, tarifs, debut, fin);
    }

    public static decimal Calculer(decimal prix, List<Tarif> tarifs, DateOnly debut, DateOnly fin)
    {
        decimal total = 0;
        for (var jour = debut; jour < fin; jour = jour.AddDays(1))
        {
            var weekend = jour.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var pourcent = tarifs
                .Where(t => jour >= t.DateDebut && jour <= t.DateFin && (t.Type != TypeTarif.Weekend || weekend))
                .Sum(t => t.Prix);
            total += prix * (100 + Math.Max(pourcent, -90)) / 100;
        }
        return Math.Round(total, 2);
    }
}