using Api.Common.Api.Extension;
using Api.Common.Api.Requests;
using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Graves.GetGravess;

public record GetGravesQuery(
    Guid CemeteryId,
    int Page,
    int PageSize
) : IQuery<PagedList<GraveDetailsDto>>, IPagedRequest;
