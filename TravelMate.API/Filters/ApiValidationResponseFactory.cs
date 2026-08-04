using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Filters;

/// <summary>
/// Creates standardized model validation responses.
/// </summary>
public static class ApiValidationResponseFactory
{
    /// <summary>
    /// Builds a bad request response from model state.
    /// </summary>
    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(error => error.ErrorMessage))
            .ToArray();

        return new BadRequestObjectResult(ApiResponse<object>.Fail("Validation failed.", errors));
    }
}
