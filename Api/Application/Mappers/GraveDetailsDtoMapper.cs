using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class GraveDetailsDtoMapper
{
    public static GraveDetailsDto MapFromGrave(Grave grave)
    {
        return new GraveDetailsDto(
            Id: grave.Id,
            CemeteryId: grave.CemeteryId,
            Section: grave.Section,
            Row: grave.Row,
            PlotNumber: grave.PlotNumber,
            PhotoUrl: grave.BestPhotoUrl,
            Location: grave.Location
        );
    }
}
