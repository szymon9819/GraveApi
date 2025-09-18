using Api.Application.Mappers;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Graves.GetGraves;

public class GetGravesQueryHandler : IQueryHandler<GetGravesQuery, PagedList<GraveDetailsDto>>
{
    private readonly IAppDbContext _appDbContext;

    public GetGravesQueryHandler(IAppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<PagedList<GraveDetailsDto>> Handle(GetGravesQuery query, CancellationToken cancellationToken)
    {
        return await _appDbContext.Graves
            .AsNoTracking()
            .Where(g => g.CemeteryId == query.CemeteryId)
            .Select(grave => GraveDetailsDtoMapper.MapFromGrave(grave))
            .ToPagedListAsync(query, cancellationToken);
    }
}
