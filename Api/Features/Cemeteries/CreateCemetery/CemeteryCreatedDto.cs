using Api.Domain.Entities;
using Api.Domain.ValueObjects;

namespace Api.Features.Cemeteries.CreateCemetery;

public record CemeteryCreatedDto(
    Guid Id,
    string Name,
    Address Address,
    GeoLocation? GeoLocation)
{
}
