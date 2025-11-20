using Garage.Domain.Entities;
using Garage.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Garage.Infrastructure.Persistence;

public class GarageDbContext : IdentityDbContext<ApplicationUser>
{
    public GarageDbContext(DbContextOptions<GarageDbContext> options) : base(options) { }

    public DbSet<Domain.Entities.Garage> Garages { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<Allocation> Allocations { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Allocation>()
            .HasMany(a => a.Vehicles)
            .WithOne()
            .HasForeignKey("AllocationId");

        builder.Entity<Domain.Entities.Garage>()
            .HasMany(g => g.Allocations)
            .WithOne()
            .HasForeignKey(a => a.GarageId);

        builder.Entity<Vehicle>().HasIndex(v => v.Plate).IsUnique();
    }
}
