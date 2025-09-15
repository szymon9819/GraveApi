using Api.Common.Api.Extension;
using Api.Infra;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Cemeteries.GetCemeteries;

public class
    GetCemeteriesCommandHandler : IRequestHandler<GetCemeteriesCommand, PagedList<CemeteryDetailsWithGraveAmountDto>>
{
    private readonly IAppDbContext _dbContext;

    public GetCemeteriesCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // todo Add dedicated column for grave amount and update it on create/delete actions

    public async Task<PagedList<CemeteryDetailsWithGraveAmountDto>> Handle(
        GetCemeteriesCommand request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Cemeteries
            .AsNoTracking()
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
            .ToPagedListAsync(request, cancellationToken);
    }
}
