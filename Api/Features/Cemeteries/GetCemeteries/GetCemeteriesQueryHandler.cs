using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Cemeteries.GetCemeteries;

public class
    GetCemeteriesQueryHandler : IQueryHandler<GetCemeteriesQuery, PagedList<CemeteryDetailsWithGraveAmountDto>>
{
    private readonly IAppDbContext _dbContext;

    public GetCemeteriesQueryHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // todo Add dedicated column for grave amount and update it on create/delete actions

    public async Task<PagedList<CemeteryDetailsWithGraveAmountDto>> Handle(
        GetCemeteriesQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Cemeteries
            .Include(c => c.Address)
            .Include(c => c.Graves)
            .Select(c => new CemeteryDetailsWithGraveAmountDto(
                    c.Id,
                    c.Name,
                    c.Address,
                    c.Graves.Count(),
                    c.GeoLocation
                )
            )
            .AsNoTracking()
            .ToPagedListAsync(request, cancellationToken);
    }
}
