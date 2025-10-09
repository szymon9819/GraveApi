using Api.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;
using Serilog;

namespace Api;

public static class ConfigureApp
{
    public static async Task Configure(this WebApplication app)
    {
        app.UseSerilogRequestLogging(opts =>
        {
            opts.GetLevel = (httpContext, elapsed, ex) =>
            {
                var path = httpContext.Request.Path;

                if (path.StartsWithSegments("/scalar") || path.StartsWithSegments("/openapi"))
                {
                    return Serilog.Events.LogEventLevel.Verbose;
                }

                return ex == null
                    ? Serilog.Events.LogEventLevel.Information
                    : Serilog.Events.LogEventLevel.Error;
            };
        });

        app.MapOpenApi();
        app.MapScalarApiReference();

        app.UseCors("FrontendDev");

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseHttpsRedirection();

        if (app.Environment.IsDevelopment())
        {
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider =
                    new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "storage/uploads")),
                RequestPath = "/uploads"
            });
        }

        app.MapEndpoints();

        await app.EnsureDatabaseCreated();
    }

    private static async Task EnsureDatabaseCreated(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();
    }
}
