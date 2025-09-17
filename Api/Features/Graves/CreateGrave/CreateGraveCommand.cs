using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Graves.CreateGrave;

public record CreateGraveCommand(
    Guid CemeteryId,
    string Section,
    string Row,
    string PlotNumber,
    double Longitude,
    double Latitude,
    string? PhotoUrl
    ) : ICommand<GraveDetailsDto>;
