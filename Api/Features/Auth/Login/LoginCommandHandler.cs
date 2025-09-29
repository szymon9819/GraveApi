using Api.Application.Auth;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Auth.Login;

public class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResultDto?>
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtProvider _jwtProvider;

    public LoginCommandHandler(UserManager<User> userManager, IJwtProvider jwtProvider)
    {
        _userManager = userManager;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResultDto?> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(command.Email);

        if (user is null)
        {
            return null;
        }

        if (!await _userManager.CheckPasswordAsync(user, command.Password))
        {
            return null;
        }

        var accessToken = await _jwtProvider.GenerateTokenAsync(user);
        var refreshToken = _jwtProvider.GenerateRefreshToken(user);

        return new LoginResultDto(
            accessToken: accessToken,
            refreshToken: refreshToken
        );
    }
}
