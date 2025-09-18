using Api.Application.Mappers;
using Api.Common.CQRS;
using Api.Features.Common;
using Api.Infra;

namespace Api.Features.Graves.GetGrave;

public class GetGraveQueryHandler : IQueryHandler<GetGraveQuery, GraveDetailsDto?>
{
    private readonly IAppDbContext _dbContext;

    public GetGraveQueryHandler(
        IAppDbContext dbContext
    )
    {
        _dbContext = dbContext;
    }

    public async Task<GraveDetailsDto?> Handle(GetGraveQuery request, CancellationToken cancellationToken)
    {
        var grave = await _dbContext.Graves.FindAsync(request.GraveId);

        if (grave == null)
        {
            return null;
        }

        return GraveDetailsDtoMapper.MapFromGrave(grave);
    }
}
