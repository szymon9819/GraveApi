using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Orders.CreateOrder;

public record CreateOrderCommand(
    Guid ClientId,
    Guid GraveId,
    DateTime RequestedAtDateUtc,
    string? Note,
    IReadOnlyCollection<OrderItemDto> Items
) : ICommand<OrderDto>;
