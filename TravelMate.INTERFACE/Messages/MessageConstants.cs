namespace TravelMate.INTERFACE.Messages;

/// <summary>
/// Contains reusable response messages.
/// </summary>
public static class MessageConstants
{
    /// <summary>Entity was not found.</summary>
    public const string NotFound = "Requested resource was not found.";

    /// <summary>Authentication failed.</summary>
    public const string InvalidCredentials = "Invalid email or password.";

    /// <summary>Operation was rejected.</summary>
    public const string Forbidden = "You are not allowed to access this resource.";
}
