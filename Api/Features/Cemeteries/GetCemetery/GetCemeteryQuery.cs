using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;

namespace Api.Features.Cemeteries.GetCemetery;

public record GetCemeteryQuery(
    Guid CemeteryId
) : IQuery<CemeteryDetailsDto?>;
