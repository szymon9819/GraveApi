namespace Api.Domain.Enums;

public static class UserRoles
{
    public const string Client = "client";
    public const string Contractor = "contractor";
    public const string Admin = "admin";

    public static string[] GetRoles => new[] { Client, Contractor, Admin };
}
