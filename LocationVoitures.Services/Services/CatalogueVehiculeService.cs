using System.Net.Http.Json;

namespace LocationVoitures.Services.Services;

public class CatalogueVehiculeService(HttpClient http)
{
    private record WikiReponse(WikiQuery? Query);
    private record WikiQuery(List<WikiPage> Pages);
    private record WikiPage(WikiImage? Thumbnail);
    private record WikiImage(string Source);

    public async Task<string?> GetPhotoAsync(string marque, string modele)
    {
        try
        {
            var titre = Uri.EscapeDataString($"{marque} {modele}");
            var url = "https://en.wikipedia.org/w/api.php?action=query&prop=pageimages&piprop=thumbnail" +
                      $"&pithumbsize=600&redirects=1&format=json&formatversion=2&titles={titre}";
            var reponse = await http.GetFromJsonAsync<WikiReponse>(url);
            return reponse?.Query?.Pages.FirstOrDefault()?.Thumbnail?.Source;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return null;
        }
    }
    private record Reponse(List<Modele> Results);
    private record Modele(string Model_Name);

    public async Task<List<string>> GetModelesAsync(string marque)
    {
        try
        {
            var url = $"https://vpic.nhtsa.dot.gov/api/vehicles/GetModelsForMake/{Uri.EscapeDataString(marque)}?format=json";
            var reponse = await http.GetFromJsonAsync<Reponse>(url);
            return reponse?.Results.Select(m => m.Model_Name).Distinct().Order().ToList() ?? [];
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return []; // API unavailable: the user types the model
        }
    }
    public async Task<Dictionary<string, string>> GetCategoriesAsync(string marque)
    {
        var resultat = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (type, libelle) in new[] { ("car", "Voiture"), ("mpv", "SUV / Monospace"), ("truck", "Utilitaire") })
        {
            try
            {
                var url = "https://vpic.nhtsa.dot.gov/api/vehicles/GetModelsForMakeYear/make/" +
                          $"{Uri.EscapeDataString(marque)}/vehicletype/{type}?format=json";
                var reponse = await http.GetFromJsonAsync<Reponse>(url);
                foreach (var m in reponse?.Results ?? []) resultat.TryAdd(m.Model_Name, libelle);
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException) { }
        }
        return resultat;
    }
}