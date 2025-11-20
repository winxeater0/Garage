using Garage.Application.DTOs;
namespace Garage.Application.Interfaces;
public interface IPaymentService
{
    System.Threading.Tasks.Task<PaymentResponse> CreateAsync(PaymentRequest request, string ownerId);
}
