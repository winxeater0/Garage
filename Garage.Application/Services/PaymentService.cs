using Garage.Application.DTOs;
using Garage.Application.Interfaces;
using Garage.Domain.Entities;
using Garage.Infrastructure.Persistence;

namespace Garage.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly GarageDbContext _db;
    public PaymentService(GarageDbContext db) => _db = db;

    public async System.Threading.Tasks.Task<PaymentResponse> CreateAsync(PaymentRequest request, string ownerId)
    {
        // Basic validation: allocation belongs to owner
        var alloc = await _db.Allocations.FindAsync(request.AllocationId);
        if (alloc == null) throw new System.Exception("Allocation not found");
        if (alloc.OwnerId != ownerId) throw new System.UnauthorizedAccessException("Not owner of allocation");

        var payment = new Payment
        {
            Id = System.Guid.NewGuid(),
            AllocationId = request.AllocationId,
            Amount = request.Amount,
            Method = request.Method,
            PixReceiptBase64 = request.Method == PaymentMethod.Pix ? request.PixBase64 : null,
            PaidAt = System.DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
        return new PaymentResponse { Id = payment.Id, AllocationId = payment.AllocationId };
    }
}
