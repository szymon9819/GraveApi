using System.Security.Claims;
using Api.Common.Api;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Client.UploadClientAvatar;

public class UploadClientAvatar : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/avatar", Handle)
            .WithSummary("Upload current user's avatar")
            .DisableAntiforgery()
            .Accepts<IFormFile>("multipart/form-data")
            .RequireAuthorization()
            .WithRequestValidation<UploadClientAvatarValidator>();
    }

    private static async Task<Ok<UploadAvatarResultDto>> Handle(
        ClaimsPrincipal user,
        [FromForm] IFormFile file,
        ICommandHandler<UploadClientAvatarCommand, UploadAvatarResultDto> commandHandler,
        CancellationToken cancellationToken
    )
    {
        var command = new UploadClientAvatarCommand(user.GetUserId(), file);

        UploadAvatarResultDto result = await commandHandler.Handle(command, cancellationToken);

        return TypedResults.Ok(result);
    }
}
