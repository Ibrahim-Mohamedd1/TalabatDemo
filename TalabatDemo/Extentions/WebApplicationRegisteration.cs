using DomainLayer.Contracts;
using Microsoft.AspNetCore.Hosting.Builder;
using TalabatDemo.CustomMiddleWares;

namespace TalabatDemo.Extentions
{
    public static class WebApplicationRegisteration
    {
        public async static Task SeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seedObj = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await seedObj.DataSeedAsync();
            await seedObj.IdentityDataSeedAsync();
        }

        public  static IApplicationBuilder UseCustomExceptionMiddleWare(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomEsceptionHandlerMiddleWare>();
            return app;
        }
    }
}
