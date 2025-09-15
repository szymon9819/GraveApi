using Api.Domain.ValueObjects;

namespace Api.Features.Common;

public record GraveDetailsDto(
    Guid Id,
    Guid CemeteryId,
    string Section,
    string Row,
    string PlotNumber,
    string? PhotoUrl,
    GeoLocation? Location
);
