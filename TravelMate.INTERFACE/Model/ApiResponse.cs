namespace TravelMate.INTERFACE.Model;

/// <summary>
/// Standard API response envelope used by every endpoint.
/// </summary>
public sealed class ApiResponse<T>
{
    /// <summary>
    /// Gets or sets a value indicating whether the operation succeeded.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets a human-readable response message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the response payload.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Gets or sets validation or processing errors.
    /// </summary>
    public IReadOnlyCollection<string> Errors { get; set; } = [];

    /// <summary>
    /// Creates a successful response.
    /// </summary>
    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    /// <summary>
    /// Creates a failed response.
    /// </summary>
    public static ApiResponse<T> Fail(string message, IReadOnlyCollection<string>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors ?? []
    };
}
