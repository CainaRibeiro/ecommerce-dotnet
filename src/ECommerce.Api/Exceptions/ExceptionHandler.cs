using ECommerce.Application.Common.Exceptions;

namespace ECommerce.Api.Exceptions;

public static class ExceptionHandler
{
    public static async Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            UnauthorizedAccessException => new ExceptionResponse(StatusCodes.Status401Unauthorized, exception.Message),
            UserNotFoundException => new ExceptionResponse(StatusCodes.Status404NotFound, exception.Message),
            _ => new ExceptionResponse(StatusCodes.Status500InternalServerError, "Internal server error")
        };

        context.Response.StatusCode = response.StatusCode;

        await context.Response.WriteAsJsonAsync(response);
    }
}