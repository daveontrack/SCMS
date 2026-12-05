using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace SCMS.Api.Middleware;

public class ExceptionHandlingMiddleware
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception processing request {Path}", context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            var (status, title) = ex switch
            {
                ArgumentException => (StatusCodes.Status400BadRequest, "Bad request"),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
                _ => (StatusCodes.Status500InternalServerError, "Internal server error")
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : ex.Message,
                Instance = context.Request.Path
            };

            if (context.Items.TryGetValue("RequestId", out var rid) && rid is string r)
            {
                problem.Extensions["requestId"] = r;
            }

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}