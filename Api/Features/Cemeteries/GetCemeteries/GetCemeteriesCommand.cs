using Api.Common.Api.Extension;
using Api.Common.Api.Requests;
using MediatR;

namespace Api.Features.Cemeteries.GetCemeteries;

public record GetCemeteriesCommand(
    int Page,
    int PageSize
) : IRequest<PagedList<CemeteryDetailsWithGraveAmountDto>>, IPagedRequest;
