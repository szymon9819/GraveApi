using Api.Common.Api.Extension;
using Api.Features.Common;
using Api.Infra;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Graves.GetGravess;

public class GetGravesCommandHandler : IRequestHandler<GetGravesCommand, PagedList<GraveDetailsDto>>
{
    private readonly IAppDbContext _appDbContext;

    public GetGravesCommandHandler(IAppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<PagedList<GraveDetailsDto>> Handle(GetGravesCommand request, CancellationToken cancellationToken)
    {
        return await _appDbContext.Graves
            .AsNoTracking()
            .Where(g => g.CemeteryId == request.CemeteryId)
            .Select(grave => new GraveDetailsDto(
                    grave.Id,
                    grave.CemeteryId,
                    grave.Section,
                    grave.Row,
                    grave.PlotNumber,
                    grave.BestPhotoUrl,
                    grave.Location
                )
            ).ToPagedListAsync(request, cancellationToken);
    }
}
