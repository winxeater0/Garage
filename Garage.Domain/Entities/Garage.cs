namespace Garage.Domain.Entities;

public class Garage
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public string? OwnerId { get; set; }
    public ICollection<Allocation> Allocations { get; set; } = new List<Allocation>();
}
