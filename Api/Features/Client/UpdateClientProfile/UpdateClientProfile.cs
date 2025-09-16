using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Client.UpdateClientProfile;

public class UpdateClientProfile : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("{id:guid}", Handle)
            .WithSummary("Update client profile information")
            .WithRequestValidation<UpdateClientProfileValidator>();
    }

    private static async Task<Ok<ClientDto>> Handle(
        Guid id,
        UpdateClientProfileCommand command,
        ICommandHandler<UpdateClientProfileCommand, ClientDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        command.UserId = id;

        ClientDto clientDto = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Ok(clientDto);
    }
}
