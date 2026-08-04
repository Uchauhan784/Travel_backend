namespace TravelMate.UTILITY.Extension;

/// <summary>
/// Provides string extension helpers.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Returns true when a string contains useful text.
    /// </summary>
    public static bool HasValue(this string? value) => !string.IsNullOrWhiteSpace(value);
}
