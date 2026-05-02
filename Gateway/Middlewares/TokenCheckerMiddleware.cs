namespace Gateway.Middlewares
{
    public class TokenCheckerMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var requestPath = context.Request.Path.Value!;
            if(requestPath.Equals("/") ||
                requestPath.Contains("accounts/login", StringComparison.InvariantCultureIgnoreCase) ||
                requestPath.Contains("accounts/register", StringComparison.InvariantCultureIgnoreCase))
            {
                await next(context);
            }
            else
            {
                var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
                if(authHeader is null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Access denied");
                }
                else
                {
                    await next(context);
                }
            }
        }
    }
}
