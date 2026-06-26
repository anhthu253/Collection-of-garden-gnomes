using System.Net;
using System.Text.Json;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception occurred");

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        try
        {
            throw exception;
        }
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = 404;
        }
        catch (KeyNotFoundException ex)
        {
            context.Response.StatusCode = 404;
        }
        catch (ArgumentException ex)
        {
            context.Response.StatusCode = 400;
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
        }

        var response = new
        {
            message = exception.Message,
            statusCode = context.Response.StatusCode
        };

        var json = JsonSerializer.Serialize(response);

        return context.Response.WriteAsync(json);
    }
}