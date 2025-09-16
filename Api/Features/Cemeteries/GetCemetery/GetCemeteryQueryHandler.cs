using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Cemeteries.GetCemetery
{
    public class GetCemeteryQueryHandler : IQueryHandler<GetCemeteryQuery, CemeteryDetailsDto?>
    {
        private readonly IAppDbContext _dbContext;

        public GetCemeteryQueryHandler(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CemeteryDetailsDto?> Handle(GetCemeteryQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Cemeteries
                .Where(c => c.Id == request.CemeteryId)
                .Select(c => new CemeteryDetailsDto(
                    c.Id,
                    c.Name,
                    c.Address,
                    c.GeoLocation
                ))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
