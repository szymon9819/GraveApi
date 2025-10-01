using System.Net;
using Api.Features.Orders.GetOrder;
using Api.IntegrationTests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Routing;

namespace Api.IntegrationTests.Orders;

public class GetOrderTests : BaseIntegrationTest
{
    private readonly HttpClient _client;

    public GetOrderTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_GetOrder_ReturnsUnauthenticatedForAnonymous()
    {
        var orderId = Guid.NewGuid();
        var url = LinkGenerator.GetPathByName(nameof(GetOrder), new { orderId });

        var response = await _client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_GetOrder_ReturnsForbiddenForUserWithoutClientRole()
    {
        var notClient = await AuthHelper.CreateAdminAsync();

        await _client.ActingAsLoggedUserAsync(notClient, AuthHelper);

        var orderId = Guid.NewGuid();
        var url = LinkGenerator.GetPathByName(nameof(GetOrder), new { orderId });

        var response = await _client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Get_GetOrder_ReturnsOk_ForOrderOwner()
    {
        var client = await AuthHelper.CreateClientAsync();
        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemetery.Id);

        var order = await DataHelper.CreateUserOrderAsync(
            userId: client.Id,
            graveId: grave.Id,
            requestedAtDateUtc: DateTime.UtcNow.AddDays(1)
        );

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.GetAsync(
            LinkGenerator.GetPathByName(nameof(GetOrder), new { orderId = order.Id })
            );

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Get_GetOrder_ReturnsNotFound_ForNoneExistingOrder()
    {
        var client = await AuthHelper.CreateClientAsync();

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.GetAsync(
            LinkGenerator.GetPathByName(nameof(GetOrder), new { orderId = Guid.NewGuid() })
            );

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_GetOrder_ReturnsForbidden_ForDifferentClient()
    {
        var owner = await AuthHelper.CreateClientAsync("owner@example.com");
        var other = await AuthHelper.CreateClientAsync("other@example.com");

        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemetery.Id);

        var order = await DataHelper.CreateUserOrderAsync(
            userId: owner.Id,
            graveId: grave.Id,
            requestedAtDateUtc: DateTime.UtcNow.AddDays(1)
        );

        await _client.ActingAsLoggedUserAsync(other, AuthHelper);
        var response = await _client.GetAsync(
            LinkGenerator.GetPathByName(nameof(GetOrder), new { orderId = order.Id })
            );

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
