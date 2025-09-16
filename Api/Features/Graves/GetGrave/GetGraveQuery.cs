using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Graves.GetGrave;

public record GetGraveQuery(
    Guid GraveId
) : IQuery<GraveDetailsDto?>;
