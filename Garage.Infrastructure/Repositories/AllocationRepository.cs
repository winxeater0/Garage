using Garage.Domain.Entities;
using Garage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Garage.Infrastructure.Repositories;
public class AllocationRepository
{
    private readonly GarageDbContext _db;
    public AllocationRepository(GarageDbContext db) => _db = db;
    public async System.Threading.Tasks.Task<Allocation?> GetByIdAsync(System.Guid id) => await _db.Allocations.Include(a => a.Vehicles).FirstOrDefaultAsync(a => a.Id == id);
}
