using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Auth.RegisterClient;

public class RegisterClient : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/register", Handle)
            .WithSummary("Register a new client")
            .WithRequestValidation<CreateClientValidator>()
            .WithOrder(-1);
    }

    private static async Task<Ok<ClientDetailsDto>> Handle(
        CreateClientCommand command,
        ICommandHandler<CreateClientCommand, ClientDetailsDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        ClientDetailsDto clientDetailsDto = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Ok(clientDetailsDto);
    }
}
