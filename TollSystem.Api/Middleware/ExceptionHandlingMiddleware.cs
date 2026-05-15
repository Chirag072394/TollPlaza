using System.Net.Mime;
using System.Text.Json;
using FluentValidation;
using TollSystem.Shared.Common;

namespace TollSystem.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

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
        catch (ValidationException validationException)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest,
                ApiResponse<object?>.Fail("Validation failed", validationException.Errors.Select(e => e.ErrorMessage).ToList()));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found");
            await WriteProblemAsync(context, StatusCodes.Status404NotFound, ApiResponse<object?>.Fail(ex.Message));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogWarning(ex, "Argument out of range");
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, ApiResponse<object?>.Fail(ex.Message));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Bad request arguments");
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, ApiResponse<object?>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                ApiResponse<object?>.Fail("An unexpected error occurred."));
        }
    }

    private static Task WriteProblemAsync<T>(HttpContext context, int statusCode, ApiResponse<T> body)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = MediaTypeNames.Application.Json;
        var json = JsonSerializer.Serialize(body, JsonOptions);
        return context.Response.WriteAsync(json);
    }
}
