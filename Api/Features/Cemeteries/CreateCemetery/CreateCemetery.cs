using Api.Common.Api;
using Api.Common.Api.Extension;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Cemeteries.CreateCemetery;

public class CreateCemetery : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", Handle)
            .WithSummary("Creates a new cemetery")
            .WithRequestValidation<CreateCemeteryCommand>();
    }

    private static async Task<Created<CemeteryCreatedDto>> Handle(
        CreateCemeteryCommand command,
        ISender sender,
        CancellationToken cancellationToken
    )
    {
        CemeteryCreatedDto result = await sender.Send(command, cancellationToken);

        return TypedResults.Created($"/api/cemeteries/{result.Id}", result);
    }
}
