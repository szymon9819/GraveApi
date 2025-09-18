using Api.Common.Data;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Cemetery : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;

    public Address Address { get; set; } = default!;
    public GeoLocation? GeoLocation { get; set; }

    public ICollection<Grave> Graves { get; set; } = [];
}

public class Address
{
    public string Country { get; set; } = default!;
    public string City { get; set; } = default!;
    public string PostalCode { get; set; } = default!;
    public string? Street { get; set; }
}
