using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TravelMate.DOMAIN.Auth;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.INTEGRATIONSERVICES.Authentication;

/// <summary>
/// JWT token creation service.
/// </summary>
public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    /// <inheritdoc />
    public AuthResponseDto CreateToken(User user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "TravelMateAI";
        var audience = configuration["Jwt:Audience"] ?? "TravelMateAI";
        var signingKey = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is required.");
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(int.TryParse(configuration["Jwt:ExpiryMinutes"], out var minutes) ? minutes : 60);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName)
        };

        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: expiresAtUtc, signingCredentials: credentials);
        return new AuthResponseDto(user.Id, user.FullName, user.Email, new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
