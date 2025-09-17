using Api.Domain.Enums;
using Api.Domain.ValueObjects;

namespace Api.Infra.Seeders;

//todo make dedicated endities + management

public static class ServicePriceSeeder
{
    public static IReadOnlyCollection<ServicePrice> GetDefaultPrices() =>
        new List<ServicePrice>
        {
            new(ServiceCode.Candle, 8.00m),
            new(ServiceCode.CleanBasic, 99.99m),
            new(ServiceCode.Flowers, 49.99m),
            new(ServiceCode.CandleAndClean, 106.99m),
            new(ServiceCode.PostFuneralClean, 119.99m),
        };
}
