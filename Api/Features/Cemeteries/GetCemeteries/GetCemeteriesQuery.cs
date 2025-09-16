using Api.Common.Api.Extension;
using Api.Common.Api.Requests;
using Api.Common.CQRS;

namespace Api.Features.Cemeteries.GetCemeteries;

public record GetCemeteriesQuery(
    int Page,
    int PageSize
) : IQuery<PagedList<CemeteryDetailsWithGraveAmountDto>>, IPagedRequest;
