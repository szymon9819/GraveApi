using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Api.Common.Api.Extension;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal claimsPrincipal)
    {
        if (!Guid.TryParse(claimsPrincipal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId))
        {
            throw new InvalidOperationException("Invalid UserId");
        }

        return userId;
    }
}
