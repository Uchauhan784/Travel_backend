using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TravelMate.CORE.ModelBindingProvider;

/// <summary>
/// Placeholder for custom model-binding extensions.
/// </summary>
public sealed class DateOnlyModelBinderProvider : IModelBinderProvider
{
    /// <inheritdoc />
    public IModelBinder? GetBinder(ModelBinderProviderContext context) => null;
}
