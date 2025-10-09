using System.Security.Claims;
using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Features.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Client.GetClientProfile;

public class GetClientProfile : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/", Handle)
            .WithSummary("Get client profile information");
    }

    private static async Task<Ok<ClientDetailsDto>> Handle(
        ClaimsPrincipal userClaims,
        ICommandHandler<GetClientProfileCommand, ClientDetailsDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        var command = new GetClientProfileCommand(userClaims.GetUserId());

        ClientDetailsDto clientDetailsDto = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Ok(clientDetailsDto);
    }
}
