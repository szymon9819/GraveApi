using System.Net.Http.Headers;
using Api.Domain.Entities;
using Api.Infra;
using Api.IntegrationTests.Utils;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Api.IntegrationTests;

public abstract class BaseIntegrationTest
    : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime, IDisposable
{
    private readonly IntegrationTestWebAppFactory _factory;
    private readonly IServiceScope _scope;
    protected readonly AppDbContext DbContext;
    protected readonly ISender Sender;
    protected readonly TestAuthHelper<AppUser, Guid> AuthHelper;

    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
        _scope = factory.Services.CreateScope();

        DbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Sender = _scope.ServiceProvider.GetRequiredService<ISender>();
        AuthHelper = _scope.ServiceProvider.GetRequiredService<TestAuthHelper<AppUser, Guid>>();
    }

    public async Task InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose()
    {
        _scope?.Dispose();
        DbContext?.Dispose();
    }
}
