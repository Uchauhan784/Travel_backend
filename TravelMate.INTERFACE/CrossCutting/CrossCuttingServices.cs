using TravelMate.DOMAIN.Auth;
using TravelMate.INTERFACE.Model;

namespace TravelMate.INTERFACE.CrossCutting;

/// <summary>Provides access to the current authenticated user.</summary>
public interface ICurrentUserService
{
    /// <summary>Gets the current user identifier when authenticated.</summary>
    Guid? UserId { get; }
}

/// <summary>Creates JWT tokens for authenticated users.</summary>
public interface IJwtTokenService
{
    /// <summary>Creates a JWT token for the supplied user.</summary>
    AuthResponseDto CreateToken(User user);
}

/// <summary>Provides password hashing and verification.</summary>
public interface IPasswordHasher
{
    /// <summary>Hashes a password.</summary>
    string Hash(string password);

    /// <summary>Verifies a password against a stored hash.</summary>
    bool Verify(string password, string passwordHash);
}

/// <summary>Defines an AI provider abstraction.</summary>
public interface IAIProvider
{
    /// <summary>Generates AI content for a prompt.</summary>
    Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken);
}

/// <summary>Defines a weather provider abstraction.</summary>
public interface IWeatherProvider
{
    /// <summary>Gets weather for a location.</summary>
    Task<WeatherDto> GetWeatherAsync(string location, CancellationToken cancellationToken);
}

/// <summary>Defines a map provider abstraction.</summary>
public interface IMapProvider
{
    /// <summary>Searches places matching a query.</summary>
    Task<IReadOnlyList<PlaceSuggestionDto>> SearchAsync(string query, CancellationToken cancellationToken);
}
