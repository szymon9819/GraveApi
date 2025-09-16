using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Graves.CreateGrave;

public class CreateGrave : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", Handle)
            .WithSummary("Create a new grave in cemetery")
            .WithRequestValidation<CreateGraveCommand>();
    }

    private static async Task<Created<GraveDetailsDto>> Handle(
        CreateGraveCommand command,
        ICommandHandler<CreateGraveCommand, GraveDetailsDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        GraveDetailsDto result = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Created($"/api/graves/{result.Id}", result);
    }
}
