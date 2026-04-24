using Microsoft.Extensions.Options;
using UserManagementAPI.Models;
using UserManagementAPI.Options;

namespace UserManagementAPI.Middleware;

public sealed class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;
    private readonly TokenAuthOptions _options;

    public AuthenticationMiddleware(
        RequestDelegate next,
        ILogger<AuthenticationMiddleware> logger,
        IOptions<TokenAuthOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestPath = context.Request.Path.Value ?? string.Empty;

        if (ShouldSkipAuthentication(requestPath))
        {
            await _next(context);
            return;
        }

        var headerName = string.IsNullOrWhiteSpace(_options.HeaderName)
            ? "Authorization"
            : _options.HeaderName;

        if (!context.Request.Headers.TryGetValue(headerName, out var headerValues))
        {
            await WriteUnauthorizedAsync(
                context,
                "Missing Authorization header. Use 'Authorization: Bearer <token>'.");
            return;
        }

        var token = ExtractBearerToken(headerValues.ToString());
        if (string.IsNullOrWhiteSpace(token))
        {
            await WriteUnauthorizedAsync(
                context,
                "Invalid Authorization header format. Use 'Authorization: Bearer <token>'.");
            return;
        }

        if (!_options.ValidTokens.Contains(token, StringComparer.Ordinal))
        {
            _logger.LogWarning("Authentication failed for {Path}. Invalid token supplied.", requestPath);
            await WriteUnauthorizedAsync(context, "The supplied token is invalid.");
            return;
        }

        context.Items["IsAuthenticated"] = true;
        context.Items["AuthToken"] = token;

        await _next(context);
    }

    private bool ShouldSkipAuthentication(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        IEnumerable<string> publicRoutes = _options.PublicRoutes.Count == 0
            ? new[] { "/swagger", "/api/health", "/api/status" }
            : _options.PublicRoutes;

        return publicRoutes.Any(publicRoute =>
            path.StartsWith(publicRoute, StringComparison.OrdinalIgnoreCase));
    }

    private static string? ExtractBearerToken(string headerValue)
    {
        const string bearerPrefix = "Bearer ";

        return headerValue.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? headerValue[bearerPrefix.Length..].Trim()
            : null;
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var response = ApiErrorResponse.Create(
            "Unauthorized.",
            message,
            StatusCodes.Status401Unauthorized,
            context.TraceIdentifier);

        await context.Response.WriteAsJsonAsync(response);
    }
}
