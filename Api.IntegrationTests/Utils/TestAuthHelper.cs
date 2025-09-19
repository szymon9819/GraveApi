using System.Text.Json;
using Api.Common.Api.Extension;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Infra;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Api.IntegrationTests.Utils;

public sealed class TestAuthHelper<TUser, TKey>
    where TUser : IdentityUser<TKey>
    where TKey : IEquatable<TKey>
{
    private readonly IServiceProvider _services;

    public TestAuthHelper(IServiceProvider services)
    {
        _services = services;
    }

    public async Task<AppUser> CreateUserAsync(
        string email = "user@eaxmple.com",
        string password = "Password1!",
        ISet<string>? roleNames = default,
        CancellationToken ct = default)
    {
        using var scope = _services.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var existing = await userManager.FindByEmailAsync(email);

        if (existing is not null)
        {
            return existing;
        }

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "John",
            LastName = "Doe",
            AddressStreet = "Street 12",
            AddressCity = "Warsaw",
            AddressPostal = "10-122"
        };

        var create = await userManager.CreateAsync(user, password);
        if (!create.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ",
                create.Errors.Select(e => $"{e.Code}:{e.Description}")));
        }

        roleNames ??= new HashSet<string>();

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                throw new InvalidOperationException();
            }

            var addRole = await userManager.AddToRoleAsync(
                user,
                roleName
            );

            if (!addRole.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ",
                    addRole.Errors.Select(e => $"{e.Code}:{e.Description}")));
            }
        }

        await db.SaveChangesAsync(ct);

        return user;
    }

    public Task<AppUser> CreateClientAsync(
        string email = "client@example.com",
        string password = "Password1!",
        CancellationToken ct = default)
        => CreateUserAsync(email, password, new HashSet<string> { UserRoles.Client }, ct);

    public Task<AppUser> CreateContractorAsync(
        string email = "contractor@example.com",
        string password = "Pass123!",
        CancellationToken ct = default)
        => CreateUserAsync(email, password, new HashSet<string> { UserRoles.Contractor, UserRoles.Client }, ct);

    public Task<AppUser> CreateAdminAsync(
        string email = "admin@example.com",
        string password = "Password1!",
        CancellationToken ct = default)
        => CreateUserAsync(email, password, new HashSet<string> { UserRoles.Admin }, ct);

    public async Task<(string accessToken, string? refreshToken)> GetTokensAsync(AppUser user,
        CancellationToken ct = default)
    {
        using var scope = _services.CreateScope();
        var signIn = scope.ServiceProvider.GetRequiredService<SignInManager<AppUser>>();
        var principal = await signIn.CreateUserPrincipalAsync(user);

        var http = new DefaultHttpContext
        {
            RequestServices = scope.ServiceProvider,
            Response = { Body = new MemoryStream() }
        };

        await http.SignInAsync(IdentityConstants.BearerScheme, principal);
        http.Response.Body.Position = 0;

        using var doc = await JsonDocument.ParseAsync(http.Response.Body, cancellationToken: ct);
        var root = doc.RootElement;
        var access = root.GetProperty("accessToken").GetString()!;
        var refresh = root.TryGetProperty("refreshToken", out var r) ? r.GetString() : null;
        return (access, refresh);
    }
}
