using System.Net;
using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for request {TraceId}", context.TraceIdentifier);
            await WriteErrorResponseAsync(context, exception);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception exception)
    {
        var (statusCode, error, message) = MapException(exception);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiErrorResponse.Create(
            error,
            message,
            statusCode,
            context.TraceIdentifier);

        await context.Response.WriteAsJsonAsync(response);
    }

    private static (int StatusCode, string Error, string Message) MapException(Exception exception)
    {
        return exception switch
        {
            DuplicateEmailException duplicateEmailException => (
                StatusCodes.Status409Conflict,
                "Duplicate email.",
                duplicateEmailException.Message),

            ArgumentException argumentException => (
                StatusCodes.Status400BadRequest,
                "Invalid request.",
                argumentException.Message),

            UnauthorizedAccessException unauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized.",
                unauthorizedAccessException.Message),

            _ => (
                (int)HttpStatusCode.InternalServerError,
                "Internal server error.",
                "An unexpected error occurred while processing the request.")
        };
    }
}
