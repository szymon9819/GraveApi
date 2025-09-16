using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Graves.CreateGrave;

public record CreateGraveCommand(
    Guid CemeteryId,
    string Section,
    string Row,
    string PlotNumber,
    string? PhotoUrl,
    double? Longitude,
    double? Latitude
    ) : ICommand<GraveDetailsDto>;
