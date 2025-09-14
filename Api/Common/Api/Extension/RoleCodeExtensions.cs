using Api.Domain.Enums;

namespace Api.Common.Api.Extension;

public static class RoleCodeExtensions
{
    public static string GetName(this RoleCode role) => role switch
    {
        RoleCode.Client => "Client",
        RoleCode.Contractor => "Contractor",
        RoleCode.Admin => "Admin",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}
