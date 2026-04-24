using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Options;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<TokenAuthOptions>(
    builder.Configuration.GetSection(TokenAuthOptions.SectionName));

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var validationErrors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The supplied value is invalid."
                        : error.ErrorMessage)
                    .ToArray());

        var response = ApiErrorResponse.Validation(
            "Validation failed for the submitted request.",
            validationErrors,
            context.HttpContext.TraceIdentifier);

        return new BadRequestObjectResult(response);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
