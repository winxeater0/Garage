namespace Garage.Domain.Entities;

public enum PaymentMethod { Cash = 0, Pix = 1 }

public class Payment
{
    public Guid Id { get; set; }
    public Guid AllocationId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? PixReceiptBase64 { get; set; }
    public DateTime PaidAt { get; set; }
}
