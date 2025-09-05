using Api.Common.Api;
using Api.Features.Cemeteries.Common;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.GetCemetery;

public class GetCemetery : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{CemeteryId:guid}", Handle)
            .WithSummary("Gets a cemetery details by id");
    }

    private static async Task<Results<Ok<CemeteryDetailsDto>, NotFound>> Handle(
        Guid CemeteryId,
        ISender sender,
        CancellationToken cancellationToken
    )
    {
        var command = new GetCemeteryCommand(CemeteryId);
        CemeteryDetailsDto? cemeteryDetails = await sender.Send(command, cancellationToken);

        if (cemeteryDetails is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(cemeteryDetails);
    }
}
