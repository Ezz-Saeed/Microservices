
using Gateway.Middlewares;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Cache.CacheManager;

namespace Gateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            //builder.Services.AddEndpointsApiExplorer();
            builder.Configuration.AddJsonFile("ocelot.json");
            builder.Services.AddOcelot().AddCacheManager(options =>
            {
                options.WithDictionaryHandle();
            });

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
                });
            });
            var app = builder.Build();


            app.UseCors();
            app.UseHttpsRedirection();

            app.UseMiddleware<TokenCheckerMiddleware>();
            app.UseMiddleware<InterceptionMiddleware>();
            
            app.UseAuthorization();
            app.UseOcelot().Wait();

            //app.MapControllers();

            app.Run();
        }
    }
}
