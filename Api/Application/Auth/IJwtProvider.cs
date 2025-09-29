using Api.Domain.Entities;

namespace Api.Application.Auth;

public interface IJwtProvider
{
    public Task<string> GenerateTokenAsync(User user);

    public string GenerateRefreshToken(User user);

    public Task<string> GenerateTokenFromRefreshTokenAsync(string refreshToken);
}
