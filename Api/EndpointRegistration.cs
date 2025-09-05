using Api.Common.Api;
using Api.Features.Cemeteries.CreateCemetery;
using Api.Features.Cemeteries.DeleteCemetery;
using Api.Features.Cemeteries.GetCemeteries;
using Api.Features.Cemeteries.GetCemetery;
using Api.Features.Corrections.CreateCorrection;

namespace Api;

public static class EndpointRegistration
{
    public static void MapEndpoints(this WebApplication app)
    {
        var endpoints = app.MapGroup("")
            .WithOpenApi();

        endpoints.MapCemeteryEndpoints();
        endpoints.MapCorrectionsEndpoints();
    }

    private static void MapCemeteryEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/cemetery")
            .WithTags("Cemetery");

        endpoints.MapPublicGroup()
            .MapEndpoint<GetCemeteries>()
            .MapEndpoint<CreateCemetery>()
            .MapEndpoint<DeleteCemetery>()
            .MapEndpoint<GetCemetery>();
    }

    private static void MapCorrectionsEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/correction")
            .WithTags("Correction");

        endpoints.MapPublicGroup()
            .MapEndpoint<CreateCorrection>();
    }

    private static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .AllowAnonymous();
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
        where TEndpoint : IEndpoint
    {
        TEndpoint.Map(app);
        return app;
    }
}
