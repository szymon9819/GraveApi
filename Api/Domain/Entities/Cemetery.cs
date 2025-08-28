using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Cemetery
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string City { get; set; } = default!;
    public string PostalCode { get; set; } = default!;
    public string? Street { get; set; }
    public GeoLocation? Location { get; set; }

    public ICollection<Grave> Graves { get; set; } = new List<Grave>();
}