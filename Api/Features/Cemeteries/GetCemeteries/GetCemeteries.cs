using Api.Common.Api;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.GetCemeteries;

public class GetCemeteries: IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/all", Handle)
            .WithSummary("Get all cemeteries with grave amount");
    }

    private static async Task<Ok<List<CemeteryDetailsWithGraveAmountDto>>> Handle(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new GetCemeteriesCommand();

        var cemeteries = await sender.Send(command, cancellationToken);

        return TypedResults.Ok(cemeteries);
    }
}
