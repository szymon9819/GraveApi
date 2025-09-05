using Api.Domain.Entities;
using Api.Domain.ValueObjects;

namespace Api.Features.Cemeteries.GetCemeteries;

public record CemeteryDetailsWithGraveAmountDto(
    Guid Id,
    string Name,
    Address Address,
    int GraveAmount,
    GeoLocation? GeoLocation
);
