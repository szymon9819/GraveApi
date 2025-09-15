using Api.Common.Api.Extension;
using Api.Common.Api.Requests;
using Api.Features.Common;
using MediatR;

namespace Api.Features.Graves.GetGravess;

public record GetGravesCommand(
    Guid CemeteryId,
    int Page,
    int PageSize
) : IRequest<PagedList<GraveDetailsDto>>, IPagedRequest;
