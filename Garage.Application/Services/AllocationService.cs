using Garage.Application.DTOs;
using Garage.Application.Interfaces;
using Garage.Domain.Entities;
using Garage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Garage.Application.Services;

public class AllocationService : IAllocationService
{
    private readonly GarageDbContext _db;
    public AllocationService(GarageDbContext db) => _db = db;

    public async System.Threading.Tasks.Task<AllocationResponse> CreateAllocationAsync(AllocationRequest request, string ownerId)
    {
        var allocation = new Allocation
        {
            Id = System.Guid.NewGuid(),
            GarageId = request.GarageId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            OwnerId = ownerId
        };

        var vehicles = await _db.Vehicles.Where(v => request.VehicleIds.Contains(v.Id)).ToListAsync();
        foreach (var v in vehicles) allocation.Vehicles.Add(v);

        _db.Allocations.Add(allocation);
        await _db.SaveChangesAsync();

        return new AllocationResponse { Id = allocation.Id, GarageId = allocation.GarageId };
    }

    public async System.Threading.Tasks.Task<AllocationResponse?> GetByIdAsync(System.Guid id)
    {
        var alloc = await _db.Allocations.Include(a => a.Vehicles).FirstOrDefaultAsync(a => a.Id == id);
        if (alloc == null) return null;
        return new AllocationResponse { Id = alloc.Id, GarageId = alloc.GarageId };
    }
}
