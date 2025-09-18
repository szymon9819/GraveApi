using Api.Common.CQRS;

namespace Api.Features.Orders.DeleteOrder;

public record DeleteOrderCommand(
    Guid OrderId
) : ICommand<bool>;
