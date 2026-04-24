using System.Diagnostics;

namespace UserManagementAPI.Middleware;

public sealed class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(
        RequestDelegate next,
        ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? string.Empty;

        _logger.LogInformation("Incoming request: {Method} {Path}", method, path);

        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation(
            "Outgoing response: {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds}ms",
            method,
            path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}
