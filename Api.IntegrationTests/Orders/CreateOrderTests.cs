using System.Net;
using System.Net.Http.Json;
using Api.Domain.Enums;
using Api.Features.Orders.CreateOrder;
using Api.IntegrationTests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Routing;
using OrderItemDto = Api.Features.Orders.CreateOrder.OrderItemDto;

namespace Api.IntegrationTests.Orders;

public class CreateOrderTests : BaseIntegrationTest
{
    private readonly HttpClient _client;

    public CreateOrderTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_CreateOrder_ReturnsForbiddenForNoneClientRoleUser()
    {
        var user = await AuthHelper.CreateUserAsync();

        await _client.ActingAsLoggedUserAsync(user, AuthHelper);

        var response = await _client.PostAsJsonAsync(
            LinkGenerator.GetPathByName(nameof(CreateOrder)),
            new { }
        );

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Post_CreateOrder_ReturnsUnauthenticatedForNoneLoggedUser()
    {
        var response = await _client.PostAsJsonAsync(
            LinkGenerator.GetPathByName(nameof(CreateOrder)),
            new { }
        );

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_CreateOrder_ReturnsCreatedOrder()
    {
        var client = await AuthHelper.CreateClientAsync();
        var cemetery = await DataHelper.CreateCemeteryAsync();
        var grave = await DataHelper.CreateGraveAsync(cemeteryId: cemetery.Id);

        var orderItems = new[]
        {
            new OrderItemDto(Quantity:1, ServiceCode.CleanBasic)
        };

        var order = new CreateOrderCommand(
            ClientId: client.Id,
            GraveId: grave.Id,
            RequestedAtDateUtc: DateTime.UtcNow.AddDays(1),
            Note: null,
            Items: orderItems
        );

        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.PostAsJsonAsync(
            LinkGenerator.GetPathByName(nameof(CreateOrder)),
            order
            );

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
