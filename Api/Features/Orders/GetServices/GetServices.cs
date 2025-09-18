using Api.Common;
using Api.Common.Api;

namespace Api.Features.Orders.GetServices;

public class GetServices : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/services", () =>
        {
            var services = ServicePricingConfig.GetAll();

            return Results.Ok(services);
        })
        .WithSummary("Get all available services");
    }
}
