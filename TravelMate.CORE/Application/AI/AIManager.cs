using TravelMate.DOMAIN.AI;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.AI;

/// <summary>
/// Handles AI-assisted travel workflows.
/// </summary>
public sealed class AIManager(IAIProvider aiProvider, IAIHistoryRepository historyRepository) : IAIManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<AIResponseDto>> GenerateItineraryAsync(Guid userId, AITravelRequestDto request, CancellationToken cancellationToken)
        => await GenerateAndStoreAsync(userId, request.TripId, "Itinerary", $"Create a {request.Days}-day itinerary for {request.Destination}. Preferences: {request.Preferences}", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<ApiResponse<AIResponseDto>> GeneratePackingListAsync(Guid userId, AITravelRequestDto request, CancellationToken cancellationToken)
        => await GenerateAndStoreAsync(userId, request.TripId, "PackingList", $"Create a packing list for {request.Days} days in {request.Destination}. Preferences: {request.Preferences}", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<ApiResponse<AIResponseDto>> ChatAsync(Guid userId, AIChatRequestDto request, CancellationToken cancellationToken)
        => await GenerateAndStoreAsync(userId, request.TripId, "TravelChat", request.Message, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public Task<ApiResponse<IReadOnlyList<RecommendationDto>>> GetRecommendationsAsync(Guid userId, CancellationToken cancellationToken)
    {
        IReadOnlyList<RecommendationDto> recommendations = new List<RecommendationDto>
        {
            new("Tokyo", "Tech & Tradition", 95, "/images/tokyo.jpg"),
            new("Paris", "City of Romance", 85, "/images/paris.jpg")
        };
        return Task.FromResult(ApiResponse<IReadOnlyList<RecommendationDto>>.Ok(recommendations));
    }

    private async Task<ApiResponse<AIResponseDto>> GenerateAndStoreAsync(Guid userId, Guid? tripId, string feature, string prompt, CancellationToken cancellationToken)
    {
        var content = await aiProvider.GenerateAsync(prompt, cancellationToken).ConfigureAwait(false);
        try
        {
            await historyRepository.AddAsync(new AIHistory
            {
                UserId = userId,
                TripId = tripId,
                Feature = feature,
                Prompt = prompt,
                Response = content
            }, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            // History audit persistence fallback for demo/unauthenticated requests with non-existent User/Trip IDs
        }

        return ApiResponse<AIResponseDto>.Ok(new AIResponseDto(content));
    }
}
