using Api.Common.Api;
using Api.Common.CQRS;
using Api.Features.Common;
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
        IQueryHandler<GetGraveQuery, GraveDetailsDto?> queryHandler,
        CancellationToken cancellationToken
    )
    {
        var query = new GetGraveQuery(graveId);

        GraveDetailsDto? graveDetails = await queryHandler.Handle(query, cancellationToken);

        if (graveDetails is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(graveDetails);
    }
}
