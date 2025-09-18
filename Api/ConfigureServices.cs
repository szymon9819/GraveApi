using Api.Application.Registration;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Api.Infra;
using Api.Infra.Email;
using Api.Infra.Interceptors;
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
        builder.AddCqrs();
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        builder.Services.AddSingleton<IEmailDispatcher, SmtpEmailDispatcher>();
        builder.Services.AddSingleton<IEmailSender<AppUser>, SmtpEmailSender>();

        builder.Services.AddScoped<IRegistrationEmailService, RegistrationEmailService>();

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
        builder.Services.AddSingleton<SoftDeleteInterceptor>();

        builder.Services.AddDbContext<AppDbContext>((serviceProvider, opt) =>
            opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
                .AddInterceptors(serviceProvider.GetRequiredService<SoftDeleteInterceptor>())
        );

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

    private static void AddCqrs(this WebApplicationBuilder builder)
    {
        var assembliesToScan = new[] { typeof(Program).Assembly };

        var cqrsTypes = new[] { typeof(ICommandHandler<>), typeof(ICommandHandler<,>), typeof(IQueryHandler<,>) };

        var handlerTypes = assembliesToScan
            .SelectMany(a => a.DefinedTypes)
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.IsGenericType
            )
            .Select(typeInfo => new
            {
                Implementation = typeInfo,
                Interfaces = typeInfo.GetInterfaces()
                    .Where(type => type.IsGenericType &&
                                   cqrsTypes.Contains(type.GetGenericTypeDefinition())
                    )
            });

        var services = builder.Services;

        foreach (var typeInfo in handlerTypes)
        {
            foreach (var @interface in typeInfo.Interfaces)
            {
                services.AddScoped(@interface, typeInfo.Implementation.AsType());
            }
        }
    }
}
