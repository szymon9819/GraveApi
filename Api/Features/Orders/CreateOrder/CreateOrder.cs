using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Orders.CreateOrder;

public class CreateOrder : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", Handle)
            .WithName(nameof(CreateOrder))
            .WithSummary("Create a new order")
            .WithRequestValidation<CreateOrderCommandValidator>();
    }

    private static async Task<Created<OrderDto>> Handle(
        CreateOrderCommand command,
        ICommandHandler<CreateOrderCommand, OrderDto> commandHandler,
        LinkGenerator linkGenerator,
        CancellationToken cancellationToken
    )
    {
        OrderDto result = await commandHandler.Handle(command, cancellationToken);

        var orderDetailsUrl = linkGenerator.GetPathByName(nameof(GetOrder), values: new { orderId = result.Id });

        return TypedResults.Created(orderDetailsUrl, result);
    }
}
