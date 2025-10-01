using System.Net.Http.Headers;
using Api.Domain.Entities;
using Api.Infra;
using Api.IntegrationTests.Utils;
using MediatR;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Api.IntegrationTests;

public abstract class BaseIntegrationTest
    : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime, IDisposable
{
    private readonly IntegrationTestWebAppFactory _factory;
    private readonly IServiceScope _scope;
    protected readonly AppDbContext DbContext;
    protected readonly LinkGenerator LinkGenerator;
    protected readonly TestAuthHelper<User, Guid> AuthHelper;
    protected readonly TestDataHelper DataHelper;

    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
        _scope = factory.Services.CreateScope();

        DbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        LinkGenerator = _scope.ServiceProvider.GetRequiredService<LinkGenerator>();
        AuthHelper = _scope.ServiceProvider.GetRequiredService<TestAuthHelper<User, Guid>>();
        DataHelper = _scope.ServiceProvider.GetRequiredService<TestDataHelper>();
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
