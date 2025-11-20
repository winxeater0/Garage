using Garage.Application.Interfaces;
using Garage.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Garage.Api;

[ApiController]
[Route("api/[controller]")]
public class AllocationsController : ControllerBase
{
    private readonly IAllocationService _service;
    public AllocationsController(IAllocationService service) => _service = service;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] AllocationRequest request)
    {
        var ownerId = User?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value ?? User?.FindFirst("sub")?.Value ?? string.Empty;
        var result = await _service.CreateAllocationAsync(request, ownerId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id)
    {
        var allocation = await _service.GetByIdAsync(id);
        if (allocation == null) return NotFound();
        return Ok(allocation);
    }
}
