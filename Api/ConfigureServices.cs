using System.Security.Claims;
using Api.Application.Auth;
using Api.Application.Registration;
using Api.Application.Storage;
using Api.Common.CQRS;
using Api.Configuration;
using Api.Domain.Entities;
using Api.Infra;
using Api.Infra.Email;
using Api.Infra.Interceptors;
using Api.Infra.Storage;
using Azure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

namespace Api;

public static class ConfigureServices
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.AddConfig();
        builder.AddSerilog();

        builder.AddDatabase();

        builder.AddIdentityCore();
        builder.AddJwtAuthentication();
        builder.AddCqrs();
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        builder.Services.AddSingleton<IEmailDispatcher, SmtpEmailDispatcher>();
        builder.Services.AddSingleton<IEmailSender<User>, SmtpEmailSender>();

        builder.Services.AddScoped<IRegistrationEmailService, RegistrationEmailService>();

        builder.AddSwagger();
        builder.AddCORS();
        builder.AddStorage();

        builder.Services.Configure<ImageOptions>(builder.Configuration.GetSection("Images"));
    }

    private static void AddConfig(this WebApplicationBuilder builder)
    {
        var cwd = Directory.GetCurrentDirectory();
        var tryRoot = Path.Combine(cwd, "AppSettings");
        var basePath = Directory.Exists(tryRoot)
            ? tryRoot
            : Path.Combine(AppContext.BaseDirectory, "AppSettings");

        builder.Configuration
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();


        builder.Configuration
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        if (builder.Environment.IsProduction())
        {
            var keyVaultName = builder.Configuration.GetSection("Azure:KeyVault:Name").Value;

            if (string.IsNullOrWhiteSpace(keyVaultName))
            {
                throw new InvalidOperationException("Azure KeyVault name is missing in configuration (Azure:KeyVault:Name).");
            }

            builder.Configuration.AddAzureKeyVault(
                new Uri($"https://{keyVaultName}.vault.azure.net/"),
                new DefaultAzureCredential()
            );
        }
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

    private static void AddIdentityCore(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityCore<User>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddApiEndpoints();
    }

    private static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IJwtProvider, JwtTokenProvider>();

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(jwtOptions =>
            {
                jwtOptions.MapInboundClaims = false;
                jwtOptions.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
                jwtOptions.RequireHttpsMetadata = true;
                jwtOptions.SaveToken = true;

                var key = builder.Configuration["Jwt:Key"]
                          ?? throw new InvalidOperationException("Jwt:Key not found in configuration");

                jwtOptions.TokenValidationParameters = JwtValidationParametersFactory.Create(configuration: builder.Configuration);
            });

        builder.Services.AddAuthorization();
    }

    private static void AddSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new();
                document.Components.SecuritySchemes = new Dictionary<string, OpenApiSecurityScheme>
                {
                    ["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Name = "Authorization",
                        Description = "Send JWT in following format: Bearer {token}"
                    }
                };

                document.SecurityRequirements = new List<OpenApiSecurityRequirement>
                {
                    new()
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        }] = Array.Empty<string>()
                    }
                };

                return Task.CompletedTask;
            });
        });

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

    private static void AddCORS(this WebApplicationBuilder builder)
    {
        const string CorsPolicy = "FrontendDev";

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicy, policy =>
                policy
                    .WithOrigins("http://localhost:5173") // todo use config
                    .AllowAnyHeader()
                    .AllowAnyMethod()
            );
        });
    }

    private static void AddStorage(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddOptions<StorageOptions>()
            .Bind(builder.Configuration.GetSection("Storage"))
            .ValidateDataAnnotations()
            .Validate(static o => o.Provider is StorageProvider.Local or StorageProvider.AzureBlob,
                "Provider must be Local or AzureBlob")
            .ValidateOnStart();

        builder.Services.AddTransient(StorageFactory.Create);

        builder.Services.AddSingleton<IFileUrlResolver, FileUrlResolver>();
    }
}
