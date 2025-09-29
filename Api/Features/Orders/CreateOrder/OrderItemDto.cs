using Api.Domain.Enums;

namespace Api.Features.Orders.CreateOrder;

public record OrderItemDto(
    int Quantity,
    ServiceCode ServiceCode
    );
