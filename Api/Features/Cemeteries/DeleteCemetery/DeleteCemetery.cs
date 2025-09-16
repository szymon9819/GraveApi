using Api.Common.Api;
using Api.Common.CQRS;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.DeleteCemetery;

public class DeleteCemetery : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("{cemeteryId:guid}", Handle)
            .WithSummary("Deletes a cemetery by its ID");
    }

    private static async Task<Results<NoContent, NotFound>> Handle(
        Guid cemeteryId,
        ICommandHandler<DeleteCemeteryCommand, bool> commandHandler,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCemeteryCommand(cemeteryId);

        bool isDeleted = await commandHandler.Handle(command, cancellationToken);

        if (!isDeleted)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }
}
