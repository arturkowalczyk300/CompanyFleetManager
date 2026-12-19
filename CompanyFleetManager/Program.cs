using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace CompanyFleetManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //add environment variables
            builder.Configuration.AddEnvironmentVariables();

            //add identity service
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;

                //prevent brute force attacks
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = false;
            })
                .AddEntityFrameworkStores<UsersDatabaseContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthentication();
            builder.Services.AddAuthorization();

            builder.Services.AddControllers();

            //api controllers and database
            var fleetDbConnectionString = builder.Configuration.GetConnectionString("FleetDb")
                ?? throw new InvalidOperationException("Missing ConnectionStrings:FleetDb");

            builder.Services.AddDbContext<FleetDatabaseContext>(options =>
                options.UseSqlServer(fleetDbConnectionString));
            builder.Services.AddScoped<FleetDatabaseAccess>();


            var usersDbConnectionString = builder.Configuration.GetConnectionString("UsersDb")
                ?? throw new InvalidOperationException("Missing ConnectionStrings:UsersDb");

            builder.Services.AddDbContext<UsersDatabaseContext>(options =>
                options.UseSqlServer(usersDbConnectionString));
            builder.Services.AddScoped<UsersDatabaseAccess>();


            builder.Services.AddHealthChecks();


            var app = builder.Build();


            app.MapHealthChecks("/health");


            // add admin account if not already created
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                Utils.CreateRoles(
                    services.GetRequiredService<UserManager<IdentityUser>>(),
                    services.GetRequiredService<RoleManager<IdentityRole>>()
                    ).Wait();
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); // Show detailed errors in development
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers(); // Map API routes to controllers
            });

            // Start the application
            app.Run();
        }
    }
}
