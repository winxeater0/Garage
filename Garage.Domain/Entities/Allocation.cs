namespace Garage.Domain.Entities;

public class Allocation
{
    public Guid Id { get; set; }
    public Guid GarageId { get; set; }
    public string OwnerId { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive => EndDate == null || EndDate > DateTime.UtcNow;
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
