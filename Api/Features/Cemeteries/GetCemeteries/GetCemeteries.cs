using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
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
        [AsParameters] GetCemeteriesQuery query,
        IQueryHandler<GetCemeteriesQuery, PagedList<CemeteryDetailsWithGraveAmountDto>> queryHandler,
        CancellationToken cancellationToken)
    {
        PagedList<CemeteryDetailsWithGraveAmountDto> cemeteries = await queryHandler.Handle(query, cancellationToken);

        return TypedResults.Ok(cemeteries);
    }
}
