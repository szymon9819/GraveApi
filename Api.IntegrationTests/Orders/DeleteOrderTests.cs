using System.Net;
using Api.Features.Orders.DeleteOrder;
using Api.IntegrationTests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Api.IntegrationTests.Orders;

public class DeleteOrderTests : BaseIntegrationTest
{
    private readonly HttpClient _client;

    public DeleteOrderTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Delete_DeleteOrder_SetsSoftDeleteFlag()
    {
        var client = await AuthHelper.CreateClientAsync();
        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemeteryId: cemetery.Id);

        var order = await DataHelper.CreateUserOrderAsync(
            userId: client.Id,
            graveId: grave.Id,
            requestedAtDateUtc: DateTime.UtcNow.AddDays(1)
        );

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.DeleteAsync(
            LinkGenerator.GetPathByName(nameof(DeleteOrder), values: new { orderId = order.Id })
            );
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var deletedOrder = await DbContext.Orders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        deletedOrder.Should().NotBeNull();
        deletedOrder!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task Delete_DeleteOrder_Returns201()
    {
        var client = await AuthHelper.CreateClientAsync();
        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemeteryId: cemetery.Id);

        var order = await DataHelper.CreateUserOrderAsync(
            userId: client.Id,
            graveId: grave.Id,
            requestedAtDateUtc: DateTime.UtcNow.AddDays(1)
        );

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.DeleteAsync(
            LinkGenerator.GetPathByName(nameof(DeleteOrder), values: new { orderId = order.Id })
        );

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_DeleteOrder_Returns403IfUserDoesNotOwnOrder()
    {
        var orderOwner = await AuthHelper.CreateClientAsync();
        var client = await AuthHelper.CreateClientAsync(email: "fakeClient@example.com");
        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemeteryId: cemetery.Id);

        var order = await DataHelper.CreateUserOrderAsync(
            userId: orderOwner.Id,
            graveId: grave.Id,
            requestedAtDateUtc: DateTime.UtcNow.AddDays(1)
        );

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.DeleteAsync(
            LinkGenerator.GetPathByName(nameof(DeleteOrder), values: new { orderId = order.Id })
        );

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Delete_DeleteOrder_Returns404IfOrderDoesNotExists()
    {
        var client = await AuthHelper.CreateClientAsync();

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.DeleteAsync(
            LinkGenerator.GetPathByName(nameof(DeleteOrder), values: new { orderId = Guid.NewGuid() })
        );

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
