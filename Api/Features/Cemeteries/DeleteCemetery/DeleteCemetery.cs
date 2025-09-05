using Api.Common.Api;
using MediatR;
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
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCemeteryCommand(cemeteryId);

        bool isDeleted = await sender.Send(command, cancellationToken);

        if (!isDeleted)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }
}
