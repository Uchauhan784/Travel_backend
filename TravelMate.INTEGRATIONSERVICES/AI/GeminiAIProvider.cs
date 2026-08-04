using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TravelMate.INTERFACE.CrossCutting;

namespace TravelMate.INTEGRATIONSERVICES.AI;

/// <summary>
/// Google Gemini provider implementation utilizing standard Google AI Studio REST API.
/// </summary>
public sealed class GeminiAIProvider(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<GeminiAIProvider> logger) : IAIProvider
{
    /// <inheritdoc />
    public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        var apiKey = configuration["ExternalServices:Gemini:ApiKey"]?.Trim();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("Gemini API key is missing or not configured in appsettings.json.");
            return $"AI provider is not configured. Prompt received: {prompt}";
        }

        var apiVersion = configuration["ExternalServices:Gemini:ApiVersion"] ?? "v1";
        var model = configuration["ExternalServices:Gemini:Model"] ?? "gemini-1.5-flash";
        var requestUrl = $"{apiVersion}/models/{model}:generateContent?key={apiKey}";

        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync(requestUrl, requestBody, cancellationToken).ConfigureAwait(false);
            var responseString = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("Google Gemini API error (HTTP {StatusCode}): {ResponseContent}", response.StatusCode, responseString);
                return $"Google Gemini API Error (HTTP {response.StatusCode}): {responseString}";
            }

            using var document = JsonDocument.Parse(responseString);
            var candidateText = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return candidateText ?? string.Empty;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception encountered while invoking Google Gemini API.");
            return $"Error calling Google Gemini API: {ex.Message}";
        }
    }
}
