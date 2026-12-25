using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.DataSeeding;
using GymManagementSystemOnline.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemOnline.Extensions
{
    public static class ProgramExtensions
    {

        public async static Task MigrateAndSeedAsync(this WebApplication app) 
        {
            //CLR in Normal Request
            // 1-Call Method CreateScope() => CLR Catch Container [All needed objects [services]]
            //2-Give you needed service [Context-repository-mapper--service-controller]
            //3-Response is back
            //4-CLR WIll dispose this container

            // Configure the HTTP request pipeline.

            using var scope = app.Services.CreateScope(); //you hold Container [contain all needed objects]
            //Create DI SCope Manually ===> outside control of CLR 
            //Explicit Injection
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();


            var pending = (await dbContext.Database.GetPendingMigrationsAsync());

            if (pending.Count() > 0)
            {
                logger.LogInformation($"Apply Pending Migrations with Count:{pending.Count()}");
                await dbContext.Database.MigrateAsync();

            }

            //C:\Users\Khale\Documents\Desktop\Route Work\Current Cycle\07-ASP.NET MVC\Online\GymManagementSystemSolution\GymManagementSystemOnline
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            //var folderSeedPath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","files")
            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();


            await IdentityDataSeeding.SeedIdentityAsync( userManager,roleManager, logger);

        }

    }
}
