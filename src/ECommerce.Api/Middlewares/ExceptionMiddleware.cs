namespace ECommerce.Api.Middlewares;

using ECommerce.Api.Exceptions;

public class ExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await ExceptionHandler.HandleAsync(context, ex);
        }
    }
}