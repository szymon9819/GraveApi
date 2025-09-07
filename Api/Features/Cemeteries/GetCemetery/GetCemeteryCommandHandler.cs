using Api.Features.Cemeteries.Common;
using Api.Infra;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Cemeteries.GetCemetery
{
    public class GetCemeteryCommandHandler : IRequestHandler<GetCemeteryCommand, CemeteryDetailsDto?>
    {
        private readonly IAppDbContext _dbContext;

        public GetCemeteryCommandHandler(
            IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CemeteryDetailsDto?> Handle(GetCemeteryCommand request, CancellationToken cancellationToken)
        {
            return await _dbContext.Cemeteries
                .AsNoTracking()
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
