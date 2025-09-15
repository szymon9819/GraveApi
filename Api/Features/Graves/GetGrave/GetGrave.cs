using Api.Common.Api;
using Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Graves.GetGrave;

public class GetGrave : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{graveId:guid}", Handle)
            .WithSummary("Gets a grave details by id");
    }

    private static async Task<Results<Ok<GraveDetailsDto>, NotFound>> Handle(
        Guid graveId,
        ISender sender,
        CancellationToken cancellationToken
    )
    {
        var command = new GetGraveCommand(graveId);

        GraveDetailsDto? graveDetails = await sender.Send(command, cancellationToken);

        if (graveDetails is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(graveDetails);
    }
}
