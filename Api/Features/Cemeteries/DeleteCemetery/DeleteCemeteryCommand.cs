using MediatR;

namespace Api.Features.Cemeteries.DeleteCemetery;

public record DeleteCemeteryCommand(
    Guid CemeteryId
) : IRequest<bool>;
