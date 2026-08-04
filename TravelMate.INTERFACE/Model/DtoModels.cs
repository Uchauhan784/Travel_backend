using TravelMate.UTILITY.Enums;

namespace TravelMate.INTERFACE.Model;

/// <summary>Registration request DTO.</summary>
public sealed record RegisterRequestDto(string FullName, string Email, string Password);

/// <summary>Login request DTO.</summary>
public sealed record LoginRequestDto(string Email, string Password);

/// <summary>Authentication response DTO.</summary>
public sealed record AuthResponseDto(Guid UserId, string FullName, string Email, string Token, DateTime ExpiresAtUtc);

/// <summary>User profile response DTO.</summary>
public sealed record UserProfileDto(Guid UserId, string FullName, string Email, string TravelStyle, string DietaryPreference, string AccessibilityNotes);

/// <summary>User profile update request DTO.</summary>
public sealed record UpdateProfileRequestDto(string FullName, string TravelStyle, string DietaryPreference, string AccessibilityNotes);

/// <summary>Trip creation request DTO.</summary>
public sealed record CreateTripRequestDto(string Title, string Destination, DateOnly StartDate, DateOnly EndDate, decimal BudgetAmount);

/// <summary>Trip update request DTO.</summary>
public sealed record UpdateTripRequestDto(string Title, string Destination, DateOnly StartDate, DateOnly EndDate, decimal BudgetAmount, TripStatus Status);

/// <summary>Trip response DTO.</summary>
public sealed record TripDto(Guid Id, string Title, string Destination, DateOnly StartDate, DateOnly EndDate, decimal BudgetAmount, TripStatus Status);

/// <summary>Trip day response DTO.</summary>
public sealed record TripDayDto(Guid Id, DateOnly Date, string Plan);

/// <summary>Expense creation request DTO.</summary>
public sealed record CreateExpenseRequestDto(Guid TripId, string Title, ExpenseCategory Category, decimal Amount, string Currency, DateOnly ExpenseDate);

/// <summary>Expense response DTO.</summary>
public sealed record ExpenseDto(Guid Id, Guid TripId, string Title, ExpenseCategory Category, decimal Amount, string Currency, DateOnly ExpenseDate);

/// <summary>Packing item request DTO.</summary>
public sealed record PackingItemRequestDto(Guid TripId, string Name, string Category);

/// <summary>Packing item response DTO.</summary>
public sealed record PackingItemDto(Guid Id, Guid TripId, string Name, string Category, bool IsPacked);

/// <summary>Packing item packed-state request DTO.</summary>
public sealed record SetPackingItemPackedRequestDto(bool IsPacked);

/// <summary>AI request DTO.</summary>
public sealed record AITravelRequestDto(Guid? TripId, string Destination, int Days, string Preferences);

/// <summary>AI chat request DTO.</summary>
public sealed record AIChatRequestDto(Guid? TripId, string Message);

/// <summary>AI response DTO.</summary>
public sealed record AIResponseDto(string Content);

/// <summary>Budget plan request DTO.</summary>
public sealed record BudgetPlanRequestDto(string Destination, int Days, decimal BudgetAmount);

/// <summary>Budget plan response DTO.</summary>
public sealed record BudgetPlanDto(decimal Accommodation, decimal Food, decimal Transport, decimal Activities, decimal Total, string Notes);

/// <summary>Weather response DTO.</summary>
public sealed record WeatherDto(string Location, decimal TemperatureCelsius, string Summary, int Humidity, decimal WindSpeed, decimal UvIndex, string Warning);

public sealed record PlaceSuggestionDto(string Name, double Latitude, double Longitude, double Rating = 0, string ImageUrl = "", double DistanceKm = 0, string Category = "Attraction", decimal Price = 0, string OpenUntil = "Open 24 Hours");

/// <summary>AI recommendation DTO.</summary>
public sealed record RecommendationDto(string Title, string Subtitle, int MatchPercentage, string ImageUrl);
