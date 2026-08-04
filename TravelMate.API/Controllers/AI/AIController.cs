using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.API.Controllers.Common;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.AI;

/// <summary>
/// Provides AI travel endpoints.
/// </summary>
[Route("api/ai")]
public sealed class AIController(ICurrentUserService currentUserService, IAIManager aiManager) : TravelMateControllerBase(currentUserService)
{
    /// <summary>Generates an AI itinerary.</summary>
    [HttpPost("itinerary")]
    public async Task<ActionResult<ApiResponse<AIResponseDto>>> GenerateItinerary(AITravelRequestDto request, CancellationToken cancellationToken)
        => Ok(await aiManager.GenerateItineraryAsync(CurrentUserId ?? Guid.Empty, request, cancellationToken).ConfigureAwait(false));

    /// <summary>Generates an AI packing list.</summary>
    [HttpPost("packing-list")]
    public async Task<ActionResult<ApiResponse<AIResponseDto>>> GeneratePackingList(AITravelRequestDto request, CancellationToken cancellationToken)
        => Ok(await aiManager.GeneratePackingListAsync(CurrentUserId ?? Guid.Empty, request, cancellationToken).ConfigureAwait(false));

    /// <summary>Chats with the AI travel assistant.</summary>
    [HttpPost("chat")]
    public async Task<ActionResult<ApiResponse<AIResponseDto>>> Chat(AIChatRequestDto request, CancellationToken cancellationToken)
        => Ok(await aiManager.ChatAsync(CurrentUserId ?? Guid.Empty, request, cancellationToken).ConfigureAwait(false));

    /// <summary>Gets personalized AI travel recommendations.</summary>
    [HttpGet("recommendations")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RecommendationDto>>>> GetRecommendations(CancellationToken cancellationToken)
        => Ok(await aiManager.GetRecommendationsAsync(CurrentUserId ?? Guid.Empty, cancellationToken).ConfigureAwait(false));
}
