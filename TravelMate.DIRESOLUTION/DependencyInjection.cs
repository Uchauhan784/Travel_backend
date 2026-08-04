using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TravelMate.CORE.Application.AI;
using TravelMate.CORE.Application.Auth;
using TravelMate.CORE.Application.Budget;
using TravelMate.CORE.Application.Common;
using TravelMate.CORE.Application.Expense;
using TravelMate.CORE.Application.Map;
using TravelMate.CORE.Application.Packing;
using TravelMate.CORE.Application.Profile;
using TravelMate.CORE.Application.Trip;
using TravelMate.CORE.Application.Weather;
using TravelMate.CORE.MappingProfile;
using TravelMate.INTEGRATIONSERVICES.AI;
using TravelMate.INTEGRATIONSERVICES.Authentication;
using TravelMate.INTEGRATIONSERVICES.Maps;
using TravelMate.INTEGRATIONSERVICES.Weather;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Persistence;
using TravelMate.PERSISTENCE.Database.TravelMateDb;
using TravelMate.PERSISTENCE.Repository;
using TravelMate.UTILITY.Helper;

namespace TravelMate.DIRESOLUTION;

/// <summary>
/// Registers TravelMateAI application dependencies.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds persistence, managers, integrations, and cross-cutting services.
    /// </summary>
    public static IServiceCollection AddTravelMateInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TravelMateDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("TravelMateDb"), sqlOptions =>
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null)));

        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(TravelMateMappingProfile).Assembly));
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITripRepository, TripRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IPackingRepository, PackingRepository>();
        services.AddScoped<IAIHistoryRepository, AIHistoryRepository>();
        services.AddScoped<IUserPreferenceRepository, UserPreferenceRepository>();

        services.AddScoped<IAuthManager, AuthManager>();
        services.AddScoped<ITripManager, TripManager>();
        services.AddScoped<IAIManager, AIManager>();
        services.AddScoped<IBudgetManager, BudgetManager>();
        services.AddScoped<IPackingManager, PackingManager>();
        services.AddScoped<IWeatherManager, WeatherManager>();
        services.AddScoped<IMapManager, MapManager>();
        services.AddScoped<IExpenseManager, ExpenseManager>();
        services.AddScoped<IProfileManager, ProfileManager>();

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddHttpClient<IAIProvider, GeminiAIProvider>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalServices:Gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/");
        });
        services.AddHttpClient<IWeatherProvider, OpenWeatherProvider>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalServices:OpenMeteo:BaseUrl"] ?? "https://api.open-meteo.com/");
        });
        services.AddHttpClient<IMapProvider, OpenStreetMapProvider>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalServices:OpenStreetMap:BaseUrl"] ?? "https://nominatim.openstreetmap.org/");
        });

        services.AddTravelMateJwtAuthentication(configuration);
        return services;
    }

    private static IServiceCollection AddTravelMateJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "TravelMateAI";
        var audience = configuration["Jwt:Audience"] ?? "TravelMateAI";
        var signingKey = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is required.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();
        return services;
    }
}
