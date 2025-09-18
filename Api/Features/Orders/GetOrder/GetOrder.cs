using Api.Common.Api;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Orders.GetOrder;

public class GetOrder : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{orderId:guid}", Handle)
            .WithSummary("Gets order details by id");
    }

    private static async Task<Results<Ok<OrderDetailDto>, NotFound>> Handle(
        Guid orderId,
        IQueryHandler<GetOrderDetailsQuery, OrderDetailDto?> queryHandler,
        CancellationToken cancellationToken
    )
    {
        var query = new GetOrderDetailsQuery(orderId);

        // todo add mecahnism for owner resources
        OrderDetailDto? orderDetailDto = await queryHandler.Handle(query, cancellationToken);

        if (orderDetailDto is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(orderDetailDto);
    }
}
