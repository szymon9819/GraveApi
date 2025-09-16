using Api.Common.CQRS;

namespace Api.Features.Cemeteries.DeleteCemetery;

public record DeleteCemeteryCommand(
    Guid CemeteryId
) : ICommand<bool>;
