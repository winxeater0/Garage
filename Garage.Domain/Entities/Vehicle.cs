namespace Garage.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; }
    public string Plate { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string OwnerId { get; set; } = null!;
}
