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
        app.MapPost("/orders", Handle)
        .WithSummary("Create a new order")
        .WithRequestValidation<CreateOrderCommandValidator>();
    }

    private static async Task<Created<OrderDto>> Handle(
        CreateOrderCommand command,
        ICommandHandler<CreateOrderCommand, OrderDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        OrderDto result = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Created($"/api/orders/{result.Id}", result);
    }
}
