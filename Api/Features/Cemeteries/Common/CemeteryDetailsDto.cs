using Api.Domain.Entities;
using Api.Domain.ValueObjects;

namespace Api.Features.Cemeteries.Common;

public record CemeteryDetailsDto(
    Guid Id,
    string Name,
    Address Address,
    GeoLocation? GeoLocation
    );

