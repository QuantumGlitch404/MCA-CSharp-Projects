using System.Text.Json;
using FluentValidation;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Web.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex) when (context.Request.Path.StartsWithSegments("/api"))
        {
            await HandleApiExceptionAsync(context, ex);
        }
    }

    private async Task HandleApiExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail, errors) = exception switch
        {
            EntityNotFoundException nf => (
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                nf.Message,
                (IDictionary<string, string[]>?)null),

            BusinessRuleViolationException br => (
                StatusCodes.Status409Conflict,
                "Business Rule Violation",
                br.Message,
                null),

            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation Failed",
                "One or more validation errors occurred.",
                ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

            ArgumentException ae => (
                StatusCodes.Status400BadRequest,
                "Invalid Request",
                ae.Message,
                null),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing the request.",
                null)
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception for API request {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning("API error {StatusCode} at {Path}: {Message}", statusCode, context.Request.Path, exception.Message);
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var payload = new Dictionary<string, object?>
        {
            ["type"] = $"https://httpstatuses.com/{statusCode}",
            ["title"] = title,
            ["status"] = statusCode,
            ["detail"] = detail,
            ["instance"] = context.Request.Path.Value
        };

        if (errors is not null)
        {
            payload["errors"] = errors;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
