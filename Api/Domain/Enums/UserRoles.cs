namespace Api.Domain.Enums;

public static class UserRoles
{
    public const string Client = "Client";
    public const string Contractor = "Contractor";
    public const string Admin = "Admin";

    public static string[] GetRoles => new[] { Client, Contractor, Admin };
}
