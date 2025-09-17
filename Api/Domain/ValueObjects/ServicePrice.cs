using Api.Domain.Enums;

namespace Api.Domain.ValueObjects;

public class ServicePrice
{
    public ServiceCode Code { get; init; }
    public decimal Price { get; init; }

    public ServicePrice(ServiceCode code, decimal price)
    {
        Code = code;
        Price = price;
    }
}
