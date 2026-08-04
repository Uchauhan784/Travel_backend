using TravelMate.INTERFACE.Model;

namespace TravelMate.INTERFACE.Application;

/// <summary>Defines authentication use cases.</summary>
public interface IAuthManager
{
    /// <summary>Registers a new user.</summary>
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken);

    /// <summary>Authenticates an existing user.</summary>
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken);
}

/// <summary>Defines trip management use cases.</summary>
public interface ITripManager
{
    /// <summary>Creates a trip for a user.</summary>
    Task<ApiResponse<TripDto>> CreateAsync(Guid userId, CreateTripRequestDto request, CancellationToken cancellationToken);

    /// <summary>Gets a trip by identifier.</summary>
    Task<ApiResponse<TripDto>> GetAsync(Guid userId, Guid tripId, CancellationToken cancellationToken);

    /// <summary>Lists trips for a user.</summary>
    Task<ApiResponse<IReadOnlyList<TripDto>>> ListAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Updates a trip.</summary>
    Task<ApiResponse<TripDto>> UpdateAsync(Guid userId, Guid tripId, UpdateTripRequestDto request, CancellationToken cancellationToken);

    /// <summary>Deletes a trip.</summary>
    Task<ApiResponse<bool>> DeleteAsync(Guid userId, Guid tripId, CancellationToken cancellationToken);
}

/// <summary>Defines AI travel use cases.</summary>
public interface IAIManager
{
    /// <summary>Generates an itinerary.</summary>
    Task<ApiResponse<AIResponseDto>> GenerateItineraryAsync(Guid userId, AITravelRequestDto request, CancellationToken cancellationToken);

    /// <summary>Generates a packing list.</summary>
    Task<ApiResponse<AIResponseDto>> GeneratePackingListAsync(Guid userId, AITravelRequestDto request, CancellationToken cancellationToken);

    /// <summary>Handles travel chat messages.</summary>
    Task<ApiResponse<AIResponseDto>> ChatAsync(Guid userId, AIChatRequestDto request, CancellationToken cancellationToken);

    /// <summary>Gets AI recommendations for the dashboard.</summary>
    Task<ApiResponse<IReadOnlyList<RecommendationDto>>> GetRecommendationsAsync(Guid userId, CancellationToken cancellationToken);
}

/// <summary>Defines AI budget planning use cases.</summary>
public interface IBudgetManager
{
    /// <summary>Generates a budget plan.</summary>
    Task<ApiResponse<BudgetPlanDto>> PlanAsync(BudgetPlanRequestDto request, CancellationToken cancellationToken);
}

/// <summary>Defines packing list use cases.</summary>
public interface IPackingManager
{
    /// <summary>Adds an item to a packing list.</summary>
    Task<ApiResponse<PackingItemDto>> AddAsync(Guid userId, PackingItemRequestDto request, CancellationToken cancellationToken);

    /// <summary>Lists packing items for a trip.</summary>
    Task<ApiResponse<IReadOnlyList<PackingItemDto>>> ListAsync(Guid userId, Guid tripId, CancellationToken cancellationToken);

    /// <summary>Sets an item packed state.</summary>
    Task<ApiResponse<PackingItemDto>> SetPackedAsync(Guid userId, Guid itemId, bool isPacked, CancellationToken cancellationToken);
}

/// <summary>Defines weather use cases.</summary>
public interface IWeatherManager
{
    /// <summary>Gets weather for a location.</summary>
    Task<ApiResponse<WeatherDto>> GetAsync(string location, CancellationToken cancellationToken);
}

/// <summary>Defines map use cases.</summary>
public interface IMapManager
{
    /// <summary>Searches places.</summary>
    Task<ApiResponse<IReadOnlyList<PlaceSuggestionDto>>> SearchAsync(string query, CancellationToken cancellationToken);
}

/// <summary>Defines expense tracking use cases.</summary>
public interface IExpenseManager
{
    /// <summary>Adds an expense.</summary>
    Task<ApiResponse<ExpenseDto>> AddAsync(Guid userId, CreateExpenseRequestDto request, CancellationToken cancellationToken);

    /// <summary>Lists trip expenses.</summary>
    Task<ApiResponse<IReadOnlyList<ExpenseDto>>> ListAsync(Guid userId, Guid tripId, CancellationToken cancellationToken);
}

/// <summary>Defines profile use cases.</summary>
public interface IProfileManager
{
    /// <summary>Gets a user profile.</summary>
    Task<ApiResponse<UserProfileDto>> GetAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Updates a user profile.</summary>
    Task<ApiResponse<UserProfileDto>> UpdateAsync(Guid userId, UpdateProfileRequestDto request, CancellationToken cancellationToken);
}
