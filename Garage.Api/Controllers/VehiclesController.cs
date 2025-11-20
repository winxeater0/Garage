using Garage.Infrastructure.Persistence;
using Garage.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Garage.Api;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly GarageDbContext _db;
    public VehiclesController(GarageDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vehicle v)
    {
        v.Id = Guid.NewGuid();
        _db.Vehicles.Add(v);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = v.Id }, v);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v == null) return NotFound();
        return Ok(v);
    }
}
