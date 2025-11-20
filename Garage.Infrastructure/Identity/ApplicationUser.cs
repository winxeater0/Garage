using Microsoft.AspNetCore.Identity;

namespace Garage.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
