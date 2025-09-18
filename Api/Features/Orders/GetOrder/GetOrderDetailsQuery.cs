using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Orders.GetOrder;

public record GetOrderDetailsQuery(
    Guid OrderId
) : IQuery<OrderDetailDto?>;
