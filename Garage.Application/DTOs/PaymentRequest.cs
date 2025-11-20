using Garage.Domain.Entities;
namespace Garage.Application.DTOs;
public class PaymentRequest
{
    public System.Guid AllocationId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? PixBase64 { get; set; }
}
