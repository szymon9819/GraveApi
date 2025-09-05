using Api.Common.Api;
using Api.Common.Api.Extension;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.GetCemeteries;

public class GetCemeteries : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/", Handle)
            .WithSummary("Get all cemeteries with grave amount")
            .WithRequestValidation<GetCemeteriesValidator>();
    }

    private static async Task<Ok<PagedList<CemeteryDetailsWithGraveAmountDto>>> Handle(
        [AsParameters] GetCemeteriesCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var cemeteries = await sender.Send(command, cancellationToken);

        return TypedResults.Ok(cemeteries);
    }
}
