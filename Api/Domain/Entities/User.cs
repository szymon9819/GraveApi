using Api.Common.Data;
using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class User : IdentityUser<Guid>, IEntity
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    public string AddressStreet { get; set; } = default!;
    public string AddressCity { get; set; } = default!;
    public string AddressPostal { get; set; } = default!;

    public string? AvatarUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Order> ClientOrders { get; set; } = new List<Order>();
    public ICollection<Order> ContractorOrders { get; set; } = new List<Order>();
}
