using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.DataSeeding;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Entities.Identity;
using GymManagementSystemOnline.Extensions;
using GymManagementSystemOnline.Profiles;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemOnline
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
         //DI Let CLR To Inject object from any controller when any route to this Controller
                                                         // builder.Services.AddScoped<PlanRepository>();

            builder.Services.AddScoped<IPlanRepository,PlanRepository>();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();

            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfiles([new MappingProfile(),]));

            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            builder.Services.AddScoped<ITrainerService, TrainerService>();
           // builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<IMemberShipService, MemberShipService>();

            builder.Services.AddScoped<IAttachementService, AttachementService>();
            builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();
            builder.Services.AddScoped<ISessionService, SessionService>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Lockout.MaxFailedAccessAttempts = 6;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);


            })
                .AddEntityFrameworkStores<GymDbContext>()
                .AddDefaultTokenProviders();


            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(2);
            });

            builder.Services.AddScoped<IMailService, MailService>();

            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

            //builder.Services.ConfigureApplicationCookie(options =>
            //{
            //    options.LoginPath = "/Auth/Login";
            //    options.AccessDeniedPath = "/Auth/Access"
            //});

            var app = builder.Build();

            
            
          
            await app.MigrateAndSeedAsync();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication(); //middleware will be activated to check whor are you [check if you have cookie after login request,Future Requests Must Hold Cookie]
            app.UseAuthorization();  //Middleware will be activated to check if ur role/permession match action role

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
