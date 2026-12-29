using LocationVoitures.Data;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Reflection.Metadata;

namespace LocationVoitures.Services;

public class DocumentService(AppDbContext db)
{
    // clientId is null for an agent or admin
    public async Task<byte[]?> GenererAsync(int id, int? clientId, bool facture)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var r = await db.Reservations
            .Include(r => r.Client).Include(r => r.Vehicule)
            .Include(r => r.Contrat).Include(r => r.Facture)
            .FirstOrDefaultAsync(r => r.Id == id && (clientId == null || r.ClientId == clientId));

        if (r is null || r.Statut is StatutReservation.EnAttente or StatutReservation.Annulee)
            return null;

        if (facture)
            r.Facture ??= new Facture
            {
                Numero = $"FAC-{DateTime.Today.Year}-{r.Id:D5}",
                DateEmission = DateTime.Now,
                Montant = r.PrixTotal
            };
        else
            r.Contrat ??= new Contrat { DateGeneration = DateTime.Now };
        await db.SaveChangesAsync();

        var titre = facture ? $"Facture {r.Facture!.Numero}" : $"Contrat de location n° {r.Id}";

        return QuestPDF.Fluent.Document.Create(doc => doc.Page(page =>
        {
            page.Margin(40);
            page.Header().Text(titre).FontSize(20).Bold();
            page.Content().PaddingVertical(20).Column(c =>
            {
                c.Spacing(8);
                c.Item().Text($"Client : {r.Client!.Nom} (CIN {r.Client.Cin})");
                c.Item().Text($"Permis : {r.Client.NumeroPermis}");
                c.Item().Text($"Véhicule : {r.Vehicule!.Marque} {r.Vehicule.Modele}, {r.Vehicule.Immatriculation}");
                c.Item().Text($"Période : du {r.DateDebut:dd/MM/yyyy} au {r.DateFin:dd/MM/yyyy}");
                c.Item().Text($"Total : {r.PrixTotal:N2} MAD").Bold();
                if (!facture)
                    c.Item().PaddingTop(50).Text("Signature du client :                    Signature de l'agence :");
            });
        })).GeneratePdf();
    }
}