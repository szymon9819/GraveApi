using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Application.Auth;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Api.Infra;

public enum JwtTokenType
{
    Access,
    Refresh
}

public sealed class JwtTokenProvider : IJwtProvider
{
    private const string TokenTypeClaim = "type";

    private readonly IConfiguration _configuration;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();
    private readonly UserManager<User> _userManager;

    public JwtTokenProvider(IConfiguration configuration, UserManager<User> userManager)
    {
        _configuration = configuration;
        _userManager = userManager;
    }

    public async Task<string> GenerateTokenAsync(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(TokenTypeClaim, JwtTokenType.Access.ToString().ToLowerInvariant())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var minutesStr = _configuration["Jwt:ExpireMinutes"]
                         ?? throw new InvalidOperationException("Jwt:ExpireMinutes not found in configuration");
        if (!int.TryParse(minutesStr, out var minutes) || minutes <= 0)
            throw new InvalidOperationException("Jwt:ExpireMinutes is not a valid positive integer");

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ??
                    throw new InvalidOperationException("Jwt:Issuer not found in configuration"),
            audience: _configuration["Jwt:Audience"] ??
                      throw new InvalidOperationException("Jwt:Audience not found in configuration"),
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: new SigningCredentials(GetSecurityKey(), SecurityAlgorithms.HmacSha256)
        );

        return _tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken(User user)
    {
        var expireDaysStr = _configuration["Jwt:RefreshExpireDays"]
                            ?? throw new InvalidOperationException("Jwt:RefreshExpireDays not found in configuration");
        if (!int.TryParse(expireDaysStr, out var refreshExpireDays) || refreshExpireDays <= 0)
            throw new InvalidOperationException("Jwt:RefreshExpireDays is not a valid positive integer");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(TokenTypeClaim, JwtTokenType.Refresh.ToString().ToLowerInvariant())
        };

        var issuer = _configuration["Jwt:Issuer"] ??
                     throw new InvalidOperationException("Jwt:Issuer not found in configuration");
        var audience = _configuration["Jwt:RefreshAudience"] ?? _configuration["Jwt:Audience"] ??
            throw new InvalidOperationException("Jwt:Audience not found in configuration");

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddDays(refreshExpireDays),
            signingCredentials: new SigningCredentials(GetSecurityKey(), SecurityAlgorithms.HmacSha256)
        );

        return _tokenHandler.WriteToken(token);
    }

    public async Task<string> GenerateTokenFromRefreshTokenAsync(string refreshToken)
    {
        var issuer = _configuration["Jwt:Issuer"] ??
                     throw new InvalidOperationException("Jwt:Issuer not found in configuration");
        var audience = _configuration["Jwt:RefreshAudience"] ?? _configuration["Jwt:Audience"] ??
            throw new InvalidOperationException("Jwt:Audience not found in configuration");

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = GetSecurityKey(),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role
        };

        var principal = _tokenHandler.ValidateToken(refreshToken, parameters, out var validatedToken);

        if (validatedToken is not JwtSecurityToken jwt ||
            !jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.Ordinal))
        {
            throw new SecurityTokenException("Invalid refresh token");
        }

        var tokenType = principal.FindFirst(TokenTypeClaim)?.Value;
        if (!string.Equals(tokenType, JwtTokenType.Refresh.ToString().ToLowerInvariant(), StringComparison.Ordinal))
        {
            throw new SecurityTokenException("Token is not a refresh token");
        }

        var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                        ?? throw new SecurityTokenException("Missing subject claim");

        if (!Guid.TryParse(userIdStr, out var userId))
            throw new SecurityTokenException("Subject claim has invalid format");

        var user = await _userManager.FindByIdAsync(userId.ToString())
                   ?? throw new SecurityTokenException("User not found");

        return await GenerateTokenAsync(user);
    }

    private SymmetricSecurityKey GetSecurityKey()
    {
        string key = _configuration["Jwt:Key"] ??
                     throw new InvalidOperationException("Jwt:Key not found in configuration");

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }
}
