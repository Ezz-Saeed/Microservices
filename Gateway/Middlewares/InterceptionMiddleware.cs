namespace Gateway.Middlewares
{
    public class InterceptionMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            httpContext.Request.Headers["Referrer"] = "Api-Gateway";

            await next(httpContext);
        }
    }
}
