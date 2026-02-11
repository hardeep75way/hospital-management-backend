using Hospital_Management.Helpers;
using System.Net;
using System.Text.Json;

namespace Hospital_Management.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = new ErrorResponse();

        if (exception is BusinessException)
        {
            response.StatusCode = (int)HttpStatusCode.BadRequest;
            response.Message = "Business Rule Violation";
            response.Details = exception.Message;
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            
            _logger.LogWarning(exception, "Business exception occurred");
        }
        else if (exception is UnauthorizedAccessException)
        {
            response.StatusCode = (int)HttpStatusCode.Unauthorized;
            response.Message = "Unauthorized";
            response.Details = exception.Message;
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            
            _logger.LogWarning(exception, "Unauthorized access attempted");
        }
        else if (exception is KeyNotFoundException)
        {
            response.StatusCode = (int)HttpStatusCode.NotFound;
            response.Message = "Resource Not Found";
            response.Details = exception.Message;
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            
            _logger.LogWarning(exception, "Resource not found");
        }
        else
        {
            response.StatusCode = (int)HttpStatusCode.InternalServerError;
            response.Message = "Internal Server Error";
            response.Details = "An unexpected error occurred";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            
            _logger.LogError(exception, "Unhandled exception occurred");
        }

        var jsonResponse = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(jsonResponse);
    }
}
