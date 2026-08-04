using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.INTEGRATIONSERVICES.Maps;

/// <summary>
/// OpenStreetMap Nominatim provider implementation.
/// </summary>
public sealed class OpenStreetMapProvider(HttpClient httpClient, IConfiguration configuration) : IMapProvider
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<PlaceSuggestionDto>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        var appName = configuration["ExternalServices:OpenStreetMap:ApplicationName"] ?? "TravelMateAI";
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(appName);
        using var response = await httpClient.GetAsync($"search?q={Uri.EscapeDataString(query)}&format=json&limit=5", cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));

        return document.RootElement.EnumerateArray()
            .Select(x => new PlaceSuggestionDto(
                x.GetProperty("display_name").GetString() ?? string.Empty,
                double.Parse(x.GetProperty("lat").GetString() ?? "0"),
                double.Parse(x.GetProperty("lon").GetString() ?? "0")))
            .ToList();
    }
}
