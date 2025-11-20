using Garage.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Garage.Infrastructure.Seed;

public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<Identity.ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<GarageDbContext>();

        // roles
        var roles = new[] { "Admin", "Owner" };
        foreach (var r in roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
                await roleManager.CreateAsync(new IdentityRole(r));
        }

        // admin user
        var adminEmail = "admin@garage.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new Garage.Infrastructure.Identity.ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "Administrator" };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // seed garages and vehicles (if none)
        if (!await db.Garages.AnyAsync())
        {
            db.Garages.Add(new Garage.Domain.Entities.Garage { Id = Guid.NewGuid(), Name = "Garagem A", Capacity = 5, Location = "Rua A" });
            db.Garages.Add(new Garage.Domain.Entities.Garage { Id = Guid.NewGuid(), Name = "Garagem B", Capacity = 10, Location = "Rua B" });
            await db.SaveChangesAsync();
        }

        if (!await db.Vehicles.AnyAsync())
        {
            db.Vehicles.Add(new Garage.Domain.Entities.Vehicle { Id = Guid.NewGuid(), Plate = "ABC1234", Brand = "Honda", Model = "Civic", OwnerId = admin.Id });
            db.Vehicles.Add(new Garage.Domain.Entities.Vehicle { Id = Guid.NewGuid(), Plate = "XYZ9876", Brand = "Toyota", Model = "Corolla", OwnerId = admin.Id });
            await db.SaveChangesAsync();
        }
    }
}
