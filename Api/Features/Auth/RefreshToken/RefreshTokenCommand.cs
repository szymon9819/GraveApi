using Api.Common.CQRS;

namespace Api.Features.Auth.RefreshToken;

public record RefreshTokenCommand(
    string RefreshToken
) : ICommand<string>;
