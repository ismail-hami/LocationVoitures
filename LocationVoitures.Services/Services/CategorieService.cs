using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services.Services;

public class CategorieService(AppDbContext db)
{
    public Task<List<Categorie>> GetAllAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Libelle).ToListAsync();

    public async Task<Categorie?> GetAsync(int id) => await db.Categories.FindAsync(id);

    public async Task SaveAsync(int id, string libelle, decimal tarif)
    {
        var categorie = id == 0 ? new Categorie() : await db.Categories.FindAsync(id);
        if (categorie is null) return;

        categorie.Libelle = libelle;
        categorie.TarifJournalierBase = tarif;
        if (id == 0) db.Categories.Add(categorie);
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        // Don't delete a category that still has vehicles
        if (await db.Vehicules.AnyAsync(v => v.CategorieId == id)) return false;
        await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
        return true;
    }
    public async Task<int> GetOrCreateAsync(string libelle)
    {
        var c = await db.Categories.FirstOrDefaultAsync(c => c.Libelle == libelle);
        if (c is null)
        {
            db.Categories.Add(c = new Categorie { Libelle = libelle });
            await db.SaveChangesAsync();
        }
        return c.Id;
    }
}