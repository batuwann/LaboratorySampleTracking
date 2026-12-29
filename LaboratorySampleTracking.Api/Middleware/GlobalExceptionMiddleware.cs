namespace LaboratorySampleTracking.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = exception switch
            {
                KeyNotFoundException => 404,
                InvalidOperationException => 400,
                UnauthorizedAccessException => 401,
                _ => 500
            };

            var message = context.Response.StatusCode == 500
                ? "An unexpected error occurred."
                : exception.Message;

            await context.Response.WriteAsJsonAsync(new
            {
                Message = message
            });
        }
    }
}