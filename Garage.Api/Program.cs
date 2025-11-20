using Garage.Application.Interfaces;
using Garage.Application.Services;
using Garage.Infrastructure.Identity;
using Garage.Infrastructure.Persistence;
using Garage.Infrastructure.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Garage.Api;

public partial class Program
{
    protected Program()
    {
        
    }

    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configuration
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Server=sqlserver;Database=GarageDb;User Id=sa;Password=Your_password123;";

        builder.Services.AddDbContext<GarageDbContext>(opt =>
            opt.UseSqlServer(connectionString));

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireDigit = false;
        })
            .AddEntityFrameworkStores<GarageDbContext>()
            .AddDefaultTokenProviders();

        // JWT
        var jwtKey = builder.Configuration["Jwt:Key"] ?? "very_secret_key_change_this_to_strong_one";
        var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                ValidateIssuer = false,
                ValidateAudience = false
            };
        });

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Application services registration (example)
        builder.Services.AddScoped<IAllocationService, AllocationService>();
        builder.Services.AddScoped<IPaymentService, PaymentService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        // Seed on startup (development)
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            try
            {
                var db = services.GetRequiredService<GarageDbContext>();
                await db.Database.MigrateAsync();
                await SeedData.SeedAsync(services);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
            }
        }

        await app.RunAsync();
    }
}