using Api.Common.Data;
using Api.Domain.Enums;

namespace Api.Domain.Entities;

public class OrderItem : IEntity
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public ServiceCode ServiceCode { get; set; }

    public int Quantity { get; set; }

    public Order Order { get; set; } = null!;
}
