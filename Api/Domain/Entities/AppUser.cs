using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName  { get; set; }

    public string? AddressStreet { get; set; }
    public string? AddressCity   { get; set; }
    public string? AddressPostal { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
