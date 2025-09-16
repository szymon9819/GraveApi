using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Graves.GetGravess;

public class GetGravesPaged : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("", Handle)
            .WithSummary("Get all cemetery graves with pagination")
            .WithRequestValidation<GetGravesPagedValidator>();
    }

    private static async Task<Ok<PagedList<GraveDetailsDto>>> Handle(
        [AsParameters] GetGravesQuery query,
        IQueryHandler<GetGravesQuery, PagedList<GraveDetailsDto>> queryHandler,
        CancellationToken cancellationToken)
    {
        PagedList<GraveDetailsDto> graves = await queryHandler.Handle(query, cancellationToken);

        return TypedResults.Ok(graves);
    }
}
