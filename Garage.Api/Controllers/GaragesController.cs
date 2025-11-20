using Garage.Infrastructure.Persistence;
using Garage.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Garage.Api;

[ApiController]
[Route("api/[controller]")]
public class GaragesController : ControllerBase
{
    private readonly GarageDbContext _db;
    public GaragesController(GarageDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Garages.ToListAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] Garage.Domain.Entities.Garage g)
    {
        g.Id = Guid.NewGuid();
        _db.Garages.Add(g);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = g.Id }, g);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var g = await _db.Garages.FindAsync(id);
        if (g == null) return NotFound();
        return Ok(g);
    }
}
