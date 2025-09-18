using Api.Application.Mappers;
using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;
using Api.Features.Common;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Orders.GetOrder
{
    public class GetOrderDetailsQueryHandler : IQueryHandler<GetOrderDetailsQuery, OrderDetailDto?>
    {
        private readonly IAppDbContext _dbContext;

        public GetOrderDetailsQueryHandler(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OrderDetailDto?> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Orders
                .AsNoTracking()
                .Where(o => o.Id == request.OrderId)
                .Select(o => new OrderDetailDto(
                    o.Id,
                    o.GraveId,
                    o.RequestedAtDateUtc,
                    o.Note,
                    o.BeforePhotoUrl,
                    o.AfterPhotoUrl,
                    o.Status,
                    o.StartedUtc,
                    o.CompletedUtc,
                    o.CreatedAtUtc,
                    ClientDetailsDtoMapper.MapFromAppUser(o.Client!),
                    o.Contractor != null ? ContractorDetailsDtoMapper.MapFromAppUser(o.Contractor) : null,
                    GraveDetailsDtoMapper.MapFromGrave(o.Grave!),
                    o.Items
                        .Select(orderItem => OrderItemDtoMapper.MapFromOrderItem(orderItem))
                        .ToList()
                ))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
