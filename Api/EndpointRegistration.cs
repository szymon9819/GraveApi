using Api.Common.Api;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Features.Auth.Login;
using Api.Features.Auth.RefreshToken;
using Api.Features.Auth.RegisterClient;
using Api.Features.Cemeteries.CreateCemetery;
using Api.Features.Cemeteries.DeleteCemetery;
using Api.Features.Cemeteries.GetCemeteries;
using Api.Features.Cemeteries.GetCemetery;
using Api.Features.Client.GetClientProfile;
using Api.Features.Client.UpdateClientProfile;
using Api.Features.Graves.CreateGrave;
using Api.Features.Graves.GetGrave;
using Api.Features.Graves.GetGraves;
using Api.Features.Orders.CreateOrder;
using Api.Features.Orders.DeleteOrder;
using Api.Features.Orders.GetOrder;
using Api.Features.Orders.GetServices;

namespace Api;

public static class EndpointRegistration
{
    public static void MapEndpoints(this WebApplication app)
    {
        var endpoints = app.MapGroup("/api")
            .WithOpenApi();

        endpoints.MapAuthEndpoints();

        endpoints.MapProfileEndpoints();

        endpoints.MapCemeteryEndpoints();
        endpoints.MapGraveEndpoints();
        endpoints.MapOrderEndpoints();


    }

    private static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/auth")
            .WithTags("Auth");

        endpoints.MapIdentityApi<User>();

        endpoints.MapEndpoint<RegisterClient>()
            .MapEndpoint<Login>()
            .MapEndpoint<RefreshToken>();
    }

    private static void MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapClientGroup("/profile")
            .WithTags("Profile");

        endpoints.MapEndpoint<GetClientProfile>()
            .MapEndpoint<UpdateClientProfile>();
    }

    private static void MapCemeteryEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/cemeteries")
            .WithTags("Cemetery");

        endpoints.MapPublicGroup()
            .MapEndpoint<GetCemeteries>();

        endpoints.MapAdminGroup()
            .MapEndpoint<CreateCemetery>()
            .MapEndpoint<DeleteCemetery>()
            .MapEndpoint<GetCemetery>();
    }

    private static void MapGraveEndpoints(this IEndpointRouteBuilder app)
    {
        var cemeteryGravesEndpoints = app.MapGroup("/cemeteries/{cemeteryId:guid}/graves")
            .WithTags("Grave");

        cemeteryGravesEndpoints.MapAuthGroup()
            .MapEndpoint<GetGravesPaged>();

        var graveEndpoints = app.MapGroup("/graves")
            .WithTags("Grave");

        graveEndpoints.MapAuthGroup()
            .MapEndpoint<GetGrave>()
            .MapEndpoint<CreateGrave>();
    }

    private static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/orders")
            .WithTags("Order");

        endpoints.MapPublicGroup()
            .MapEndpoint<GetServices>();

        endpoints.MapClientGroup()
            .MapEndpoint<DeleteOrder>()
            .MapEndpoint<CreateOrder>();

        endpoints.MapAuthGroup()
            .MapEndpoint<GetOrder>();
    }

    private static RouteGroupBuilder MapAuthGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .RequireAuthorization();
    }

    private static RouteGroupBuilder MapAdminGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin));
    }

    private static RouteGroupBuilder MapClientGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .RequireAuthorization(policy => policy.RequireRole(UserRoles.Client));
    }

    private static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty);
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
        where TEndpoint : IEndpoint
    {
        TEndpoint.Map(app);
        return app;
    }
}
