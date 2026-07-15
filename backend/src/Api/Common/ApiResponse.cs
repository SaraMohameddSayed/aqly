namespace Aqly.Api.Common;

// Uniform envelope for every successful response so the Angular HttpClient layer
// can rely on one shape regardless of endpoint.
public sealed class ApiResponse<T>
{
    public bool Success { get; init; } = true;
    public T? Data { get; init; }
    public string? Message { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new() { Data = data, Message = message };
}
