using Api.Application.Auth;
using Api.Common.CQRS;

namespace Api.Features.Auth.RefreshToken;

public class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, string>
{
    private readonly IJwtProvider _jwtProvider;

    public RefreshTokenCommandHandler(IJwtProvider jwtProvider)
    {
        _jwtProvider = jwtProvider;
    }

    public Task<string> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        return _jwtProvider.GenerateTokenFromRefreshTokenAsync(command.RefreshToken);
    }
}
