using System.Security.Claims;
using Api.Common;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Api.Features.Common;
using Api.Infra;

namespace Api.Features.Orders.CreateOrder;

public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, OrderDto>
{
    private readonly IAppDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateOrderCommandHandler(
        IAppDbContext dbContext,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var userId = _httpContextAccessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var customerId = Guid.Parse(userId);

        var now = DateTime.UtcNow;


        var orderId = Guid.NewGuid();
        var order = new Order()
        {
            Id = orderId,
            ClientId = customerId,
            GraveId = command.GraveId,
            RequestedAtDateUtc = command.RequestedAtDateUtc,
            Note = command.Note,
            CreatedAtUtc = now,
            Items = command.Items
                .Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ServiceCode = (Api.Domain.Enums.ServiceCode)i.ServiceCode,
                    Quantity = i.Quantity
                })
                .ToList()
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OrderDto(
            Id: order.Id,
            ClientId: order.ClientId,
            GraveId: order.GraveId,
            RequestedAtDateUtc: order.RequestedAtDateUtc,
            Note: order.Note,
            BeforePhotoUrl: order.BeforePhotoUrl,
            AfterPhotoUrl: order.AfterPhotoUrl,
            Status: order.Status,
            StartedUtc: order.StartedUtc,
            CompletedUtc: order.CompletedUtc,
            CreatedAtUtc: order.CreatedAtUtc,
            Items: order.Items.Select(i =>
                new Common.OrderItemDto(
                    Id: i.Id,
                    OrderId: order.Id,
                    Quantity: i.Quantity,
                    ServicePrice: ServicePricingConfig.GetByCode(i.ServiceCode)
                )
            ).ToList()
        );
    }
}
