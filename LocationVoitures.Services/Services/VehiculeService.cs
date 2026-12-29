using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Services.Services;

public class VehiculeService(AppDbContext db)
{
    public Task<List<Vehicule>> GetAllAsync() =>
        db.Vehicules.AsNoTracking().Include(v => v.Categorie).OrderBy(v => v.Marque).ToListAsync();

    public Task<Vehicule?> GetAsync(int id) =>
        db.Vehicules.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

    public Task<bool> ImmatriculationExisteAsync(string immatriculation, int id) =>
        db.Vehicules.AnyAsync(v => v.Immatriculation == immatriculation && v.Id != id);

    public async Task SaveAsync(Vehicule input, string? photo)
    {
        if (input.Id == 0)
        {
            if (photo != null) input.Photos.Add(photo);
            db.Vehicules.Add(input);
        }
        else
        {
            var existing = await db.Vehicules.FindAsync(input.Id);
            if (existing is null) return;

            input.Photos = [.. existing.Photos];
            if (photo != null) input.Photos.Insert(0, photo);
            db.Entry(existing).CurrentValues.SetValues(input);
        }
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (await db.Reservations.AnyAsync(r => r.VehiculeId == id)) return false;
        await db.Vehicules.Where(v => v.Id == id).ExecuteDeleteAsync();
        return true;
    }
}