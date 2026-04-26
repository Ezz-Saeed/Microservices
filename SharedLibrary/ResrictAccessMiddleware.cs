using Microsoft.AspNetCore.Http;

namespace SharedLibrary
{
    public class ResrictAccessMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var referrer = context.Request.Headers["Referrer"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(referrer))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Can't reach this resource");
                return;
            }
            else
                await next(context);
        }
    }
}
