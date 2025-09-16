using Api.Common.Api;
using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.GetCemetery;

public class GetCemetery : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{cemeteryId:guid}", Handle)
            .WithSummary("Gets a cemetery details by id");
    }

    private static async Task<Results<Ok<CemeteryDetailsDto>, NotFound>> Handle(
        Guid cemeteryId,
        IQueryHandler<GetCemeteryQuery, CemeteryDetailsDto?> queryHandler,
        CancellationToken cancellationToken
    )
    {
        var query = new GetCemeteryQuery(cemeteryId);

        CemeteryDetailsDto? cemeteryDetails = await queryHandler.Handle(query, cancellationToken);

        if (cemeteryDetails is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(cemeteryDetails);
    }
}
