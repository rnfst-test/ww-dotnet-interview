using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Forms;

namespace WildWatch.Web;

public class WildWatchApiClient
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public WildWatchApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SpeciesModel>> GetSpeciesAsync(CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<List<SpeciesModel>>("/species", JsonOptions, cancellationToken) ?? [];

    public List<SpeciesModel> GetSpeciesList()
        => _httpClient.GetFromJsonAsync<List<SpeciesModel>>("/species", JsonOptions).Result ?? [];

    public async Task<List<SpeciesStatModel>> GetSpeciesStatsAsync(CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<List<SpeciesStatModel>>("/species/stats", JsonOptions, cancellationToken) ?? [];

    public async Task<List<SightingSummaryModel>> GetRecentSightingsAsync(CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<List<SightingSummaryModel>>("/sightings/recent", JsonOptions, cancellationToken) ?? [];

    public async Task<int> CreateSightingAsync(CreateSightingModel model, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/sightings", model, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CreatedSighting>(JsonOptions, cancellationToken);
        return created!.Id;
    }

    public async Task UploadPhotosAsync(int sightingId, IReadOnlyList<IBrowserFile> files, CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();

        foreach (var file in files)
        {
            var stream = file.OpenReadStream(10 * 1024 * 1024, cancellationToken);
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "files", file.Name);
        }

        var response = await _httpClient.PostAsync($"/sightings/{sightingId}/photos", content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<int>> GetPhotoIdsAsync(int sightingId, CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<List<int>>($"/sightings/{sightingId}/photos", JsonOptions, cancellationToken) ?? [];

    public async Task<List<BadgeModel>> GetBadgesAsync(string observerName, CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<List<BadgeModel>>($"/badges/{Uri.EscapeDataString(observerName)}", JsonOptions, cancellationToken) ?? [];

    private record CreatedSighting(int Id);
}
