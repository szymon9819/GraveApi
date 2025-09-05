using MediatR;

namespace Api.Features.Cemeteries.GetCemetery;

public record GetCemeteryCommand(
    Guid CemeteryId
) : IRequest<CemeteryDetailsDto?>;
