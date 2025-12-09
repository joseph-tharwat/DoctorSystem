
using DoctorSystem.Shared.Result;

namespace DoctorSystem.Shared;

public class GlobalExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch
        {
            var result = Res.InternalError();
            context.Response.StatusCode = result.ToStatusCode();
            await context.Response.WriteAsJsonAsync(result);
        }
    }
}
