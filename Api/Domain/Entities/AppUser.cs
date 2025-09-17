using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    public string AddressStreet { get; set; } = default!;
    public string AddressCity { get; set; } = default!;
    public string AddressPostal { get; set; } = default!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
