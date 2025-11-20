namespace Garage.Application.DTOs;

public class AllocationRequest
{
    public System.Guid GarageId { get; set; }
    public System.Collections.Generic.List<System.Guid> VehicleIds { get; set; } = new();
    public System.DateTime StartDate { get; set; }
    public System.DateTime? EndDate { get; set; }
}
