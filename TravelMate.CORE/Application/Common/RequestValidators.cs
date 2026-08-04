using FluentValidation;
using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.Application.Common;

/// <summary>Validates registration requests.</summary>
public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
    }
}

/// <summary>Validates login requests.</summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

/// <summary>Validates trip creation requests.</summary>
public sealed class CreateTripRequestValidator : AbstractValidator<CreateTripRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public CreateTripRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(160);
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.BudgetAmount).GreaterThanOrEqualTo(0);
    }
}

/// <summary>Validates trip update requests.</summary>
public sealed class UpdateTripRequestValidator : AbstractValidator<UpdateTripRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public UpdateTripRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(160);
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.BudgetAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Status).IsInEnum();
    }
}

/// <summary>Validates expense requests.</summary>
public sealed class CreateExpenseRequestValidator : AbstractValidator<CreateExpenseRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public CreateExpenseRequestValidator()
    {
        RuleFor(x => x.TripId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

/// <summary>Validates packing item requests.</summary>
public sealed class PackingItemRequestValidator : AbstractValidator<PackingItemRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public PackingItemRequestValidator()
    {
        RuleFor(x => x.TripId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(80);
    }
}

/// <summary>Validates AI travel requests.</summary>
public sealed class AITravelRequestValidator : AbstractValidator<AITravelRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public AITravelRequestValidator()
    {
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Days).InclusiveBetween(1, 60);
        RuleFor(x => x.Preferences).MaximumLength(1000);
    }
}

/// <summary>Validates AI chat requests.</summary>
public sealed class AIChatRequestValidator : AbstractValidator<AIChatRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public AIChatRequestValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
    }
}

/// <summary>Validates budget planning requests.</summary>
public sealed class BudgetPlanRequestValidator : AbstractValidator<BudgetPlanRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public BudgetPlanRequestValidator()
    {
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Days).InclusiveBetween(1, 60);
        RuleFor(x => x.BudgetAmount).GreaterThan(0);
    }
}

/// <summary>Validates profile update requests.</summary>
public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequestDto>
{
    /// <summary>Initializes validator rules.</summary>
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TravelStyle).NotEmpty().MaximumLength(80);
        RuleFor(x => x.DietaryPreference).MaximumLength(200);
        RuleFor(x => x.AccessibilityNotes).MaximumLength(500);
    }
}
