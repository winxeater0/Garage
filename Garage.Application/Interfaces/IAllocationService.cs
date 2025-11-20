using Garage.Application.DTOs;
namespace Garage.Application.Interfaces;

public interface IAllocationService
{
    System.Threading.Tasks.Task<AllocationResponse> CreateAllocationAsync(AllocationRequest request, string ownerId);
    System.Threading.Tasks.Task<AllocationResponse?> GetByIdAsync(System.Guid id);
}
