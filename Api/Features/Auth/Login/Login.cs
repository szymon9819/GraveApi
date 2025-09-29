using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Features.Auth.Login;

public class Login : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/login", Handle)
            .WithSummary("Login")
            .WithRequestValidation<LoginValidator>()
            .WithOrder(-1);
    }

    private static async Task<Results<Ok<LoginResultDto>, UnauthorizedHttpResult>> Handle(
        LoginCommand command,
        ICommandHandler<LoginCommand, LoginResultDto?> commandHandler,
        CancellationToken cancellationToken
    )
    {
        LoginResultDto? loginResultDto = await commandHandler.Handle(command, cancellationToken);

        if (loginResultDto is null)
        {
            return TypedResults.Unauthorized();
        }

        return TypedResults.Ok(loginResultDto);
    }
}
