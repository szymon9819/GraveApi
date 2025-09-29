using Api.Common.Api;
using Api.Common.CQRS;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Auth.RefreshToken;

public class RefreshToken : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/refresh-token", Handle)
            .WithSummary("Refresh Token")
            .WithOrder(-1);
    }

    private static async Task<Results<Ok<string>, UnauthorizedHttpResult>> Handle(
        RefreshTokenCommand command,
        ICommandHandler<RefreshTokenCommand, string> commandHandler,
        CancellationToken cancellationToken
    )
    {
        string regeneratedAuthToken = await commandHandler.Handle(command, cancellationToken);

        if (string.IsNullOrEmpty(regeneratedAuthToken))
        {
            return TypedResults.Unauthorized();
        }

        return TypedResults.Ok(regeneratedAuthToken);
    }
}
