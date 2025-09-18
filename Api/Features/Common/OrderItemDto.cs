using Api.Domain.ValueObjects;

namespace Api.Features.Common;

public record OrderItemDto(
    Guid Id,
    Guid OrderId,
    int Quantity,
    ServicePrice ServicePrice
)
{
    public decimal TotalPrice()
    {
        return Quantity * ServicePrice.Price;
    }
}
