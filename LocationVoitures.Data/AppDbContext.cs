using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LocationVoitures.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Utilisateur, IdentityRole<int>, int>(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Administrateur> Administrateurs => Set<Administrateur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Vehicule> Vehicules => Set<Vehicule>();
    public DbSet<Tarif> Tarifs => Set<Tarif>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Contrat> Contrats => Set<Contrat>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<EtatDesLieux> EtatsDesLieux => Set<EtatDesLieux>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        => builder.Properties<decimal>().HavePrecision(10, 2);

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Vehicule>().HasIndex(v => v.Immatriculation).IsUnique();
        builder.Entity<Facture>().HasIndex(f => f.Numero).IsUnique();

        builder.Entity<Reservation>()
            .HasOne(r => r.Client).WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ClientId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.Vehicule).WithMany(v => v.Reservations)
            .HasForeignKey(r => r.VehiculeId).OnDelete(DeleteBehavior.Restrict);
    }
}