using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;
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

    private static async Task<Created<CemeteryDetailsDto>> Handle(
        CreateCemeteryCommand command,
        ICommandHandler<CreateCemeteryCommand, CemeteryDetailsDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        CemeteryDetailsDto result = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Created($"/api/cemeteries/{result.Id}", result);
    }
}
