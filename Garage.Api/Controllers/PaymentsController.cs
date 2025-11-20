using Garage.Application.Interfaces;
using Garage.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Garage.Api;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;
    public PaymentsController(IPaymentService service) => _service = service;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] PaymentRequest request)
    {
        var ownerId = User?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value ?? User?.FindFirst("sub")?.Value ?? string.Empty;
        var p = await _service.CreateAsync(request, ownerId);
        return CreatedAtAction(null, new { id = p.Id }, p);
    }
}
