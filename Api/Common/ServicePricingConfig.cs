using Api.Domain.Enums;
using Api.Domain.ValueObjects;

namespace Api.Common;

public class ServicePricingConfig
{
    private static readonly IReadOnlyDictionary<ServiceCode, ServicePrice> _catalog =
        new Dictionary<ServiceCode, ServicePrice>
        {
            { ServiceCode.Candle, new ServicePrice(ServiceCode.Candle, 8.00m) },
            { ServiceCode.CleanBasic, new ServicePrice(ServiceCode.CleanBasic, 99.99m) },
            { ServiceCode.Flowers, new ServicePrice(ServiceCode.Flowers, 49.99m) },
            { ServiceCode.CandleAndClean, new ServicePrice(ServiceCode.CandleAndClean, 106.99m) },
            { ServiceCode.PostFuneralClean, new ServicePrice(ServiceCode.PostFuneralClean, 119.99m) }
        };

    public static ServicePrice GetByCode(ServiceCode code) =>
        _catalog.TryGetValue(code, out var sp)
            ? sp
            : throw new KeyNotFoundException($"Price not found for service code '{code}'.");

    public static IReadOnlyDictionary<ServiceCode, ServicePrice> GetAll() => _catalog;
}
