using AutoMapper;
using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;
using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.MappingProfile;

/// <summary>
/// AutoMapper profile for TravelMateAI DTO mappings.
/// </summary>
public sealed class TravelMateMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TravelMateMappingProfile"/> class.
    /// </summary>
    public TravelMateMappingProfile()
    {
        CreateMap<CreateTripRequestDto, Trip>();
        CreateMap<UpdateTripRequestDto, Trip>();
        CreateMap<Trip, TripDto>();
        CreateMap<TripDay, TripDayDto>();
        CreateMap<CreateExpenseRequestDto, ExpenseItem>();
        CreateMap<ExpenseItem, ExpenseDto>();
        CreateMap<PackingItemRequestDto, PackingItem>();
        CreateMap<PackingItem, PackingItemDto>();
        CreateMap<User, UserProfileDto>()
            .ConstructUsing((src, _) => new UserProfileDto(
                src.Id,
                src.FullName,
                src.Email,
                src.Preference == null ? "Balanced" : src.Preference.TravelStyle,
                src.Preference == null ? string.Empty : src.Preference.DietaryPreference,
                src.Preference == null ? string.Empty : src.Preference.AccessibilityNotes));
        CreateMap<UpdateProfileRequestDto, UserPreference>();
    }
}
