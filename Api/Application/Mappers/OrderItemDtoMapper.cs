using Api.Common;
using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class OrderItemDtoMapper
{
    public static OrderItemDto MapFromOrderItem(OrderItem orderItem)
    {
        return new OrderItemDto(
            Id: orderItem.Id,
            OrderId: orderItem.OrderId,
            Quantity: orderItem.Quantity,
            ServicePrice: ServicePricingConfig.GetByCode(orderItem.ServiceCode)
        );
    }
}
