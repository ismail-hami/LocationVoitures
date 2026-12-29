using LocationVoitures.Data;

namespace LocationVoitures.Services.DTOs;

public record RechercheDto(DateOnly Debut, DateOnly Fin, string? Ville, string? Marque,
    int? CategorieId, decimal? PrixMax, Carburant? Carburant, BoiteVitesses? Boite);