using System.Security.Claims;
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
        app.MapPost("/", Handle)
            .WithName(nameof(UpdateClientProfile))
            .WithSummary("Update client profile information")
            .WithRequestValidation<UpdateClientProfileValidator>();
    }

    private static async Task<Ok<ClientDetailsDto>> Handle(
        ClaimsPrincipal userClaims,
        UpdateClientProfileCommand command,
        ICommandHandler<UpdateClientProfileCommand, ClientDetailsDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        command.UserId = userClaims.GetUserId();

        ClientDetailsDto clientDetailsDto = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Ok(clientDetailsDto);
    }
}
