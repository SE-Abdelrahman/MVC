using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.DataSeeding;

namespace MVC_Project.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            /*
              What happens in normal request ?
                1] a request arrives
                2] ASP .NET CORE Calls CreateScope()
                3] Your controller & GymDbContext come from scope
                4] the response is sent
                5] the scope is disposed
            */

            //Creaate DI Scope manually [Outside an http request]
            using var scope = app.Services.CreateScope();

            //resolve dbContext from the DI container
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation($"Apply {pending.Count} migrations");
                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            //var seedPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");

            await AppDataSeeding.SeedAsync(dbContext, seedPath, logger);
        }
    }
}
