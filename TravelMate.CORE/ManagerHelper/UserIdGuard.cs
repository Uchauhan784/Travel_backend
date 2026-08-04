using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.ManagerHelper;

/// <summary>
/// Provides guard helpers for authenticated user identifiers.
/// </summary>
public static class UserIdGuard
{
    /// <summary>
    /// Creates a standardized unauthorized response.
    /// </summary>
    public static ApiResponse<T> Unauthorized<T>() => ApiResponse<T>.Fail("Authentication is required.");
}
