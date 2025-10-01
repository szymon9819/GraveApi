using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Orders.DeleteOrder;

public class DeleteOrder : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("{orderId:guid}", Handle)
            .WithName(nameof(DeleteOrder))
            .WithSummary("Deletes an order by its ID")
            .WithEnsureUserOwnsEntity<Order, Guid>(orderId => orderId);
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
