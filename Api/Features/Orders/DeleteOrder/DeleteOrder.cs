using Api.Common.Api;
using Api.Common.CQRS;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Orders.DeleteOrder;

public class DeleteOrder : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("{orderId:guid}", Handle)
            .WithSummary("Deletes an order by its ID");
    }

    private static async Task<Results<NoContent, NotFound>> Handle(
        Guid orderId,
        ICommandHandler<DeleteOrderCommand, bool> commandHandler,
        CancellationToken cancellationToken)
    {
        var isDeleted = await commandHandler.Handle(
            new DeleteOrderCommand(orderId),
            cancellationToken
        );

        if (!isDeleted)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }
}
