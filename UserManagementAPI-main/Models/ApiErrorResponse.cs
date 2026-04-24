namespace UserManagementAPI.Models;

public sealed class ApiErrorResponse
{
    public string Error { get; init; } = "Request failed.";

    public string Message { get; init; } = "An unexpected error occurred.";

    public int StatusCode { get; init; }

    public string TraceId { get; init; } = string.Empty;

    public DateTimeOffset TimestampUtc { get; init; } = DateTimeOffset.UtcNow;

    public IDictionary<string, string[]>? ValidationErrors { get; init; }

    public static ApiErrorResponse Create(string error, string message, int statusCode, string traceId)
    {
        return new ApiErrorResponse
        {
            Error = error,
            Message = message,
            StatusCode = statusCode,
            TraceId = traceId,
            TimestampUtc = DateTimeOffset.UtcNow
        };
    }

    public static ApiErrorResponse Validation(
        string message,
        IDictionary<string, string[]> validationErrors,
        string traceId)
    {
        return new ApiErrorResponse
        {
            Error = "Validation failed.",
            Message = message,
            StatusCode = StatusCodes.Status400BadRequest,
            TraceId = traceId,
            TimestampUtc = DateTimeOffset.UtcNow,
            ValidationErrors = validationErrors
        };
    }
}
