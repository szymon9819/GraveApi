using Api.Domain.Entities;
using Api.Infra;
using Api.Infra.Email;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Api;

public static class ConfigureServices
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.AddConfig();
        builder.AddSerilog();

        builder.Services.AddAuthorization();
        builder.AddDatabase();

        builder.AddIdentity();

        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        builder.Services.AddSingleton<IEmailDispatcher, SmtpEmailDispatcher>();
        builder.Services.AddSingleton<IEmailSender<AppUser>, SmtpEmailSender>();

        builder.AddSwagger();
    }

    private static void AddConfig(this WebApplicationBuilder builder)
    {
        builder.Configuration
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("AppSettings/appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"AppSettings/appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
            .AddEnvironmentVariables();
    }

    private static void AddSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));
    }

    private static void AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

        builder.Services.AddScoped<IAppDbContext, AppDbContext>();
    }

    private static void AddIdentity(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityCore<AppUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddApiEndpoints();

        builder.Services.AddAuthentication()
            .AddBearerToken(IdentityConstants.BearerScheme);
    }

    private static void AddSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddOpenApi();
    }
}
