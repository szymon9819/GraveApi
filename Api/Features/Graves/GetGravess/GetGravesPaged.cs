using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Features.Common;
using MediatR;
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
        [AsParameters] GetGravesCommand command,
        ISender sender)
    {
        var graves = await sender.Send(command);

        return TypedResults.Ok(graves);
    }
}
