using Api.Features.Common;
using MediatR;

namespace Api.Features.Graves.GetGrave;

public record GetGraveCommand(
    Guid GraveId
) : IRequest<GraveDetailsDto?>;
