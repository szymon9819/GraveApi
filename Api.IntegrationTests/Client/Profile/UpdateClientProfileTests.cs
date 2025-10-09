using System.Net;
using System.Net.Http.Json;
using Api.Features.Client.UpdateClientProfile;
using Api.Features.Common;
using Api.IntegrationTests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Routing;

namespace Api.IntegrationTests.Client.Profile;

public class UpdateClientProfileTests : BaseIntegrationTest
{
    private readonly HttpClient _client;

    public UpdateClientProfileTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_CreateCemetery_Returns201()
    {
        var command = new UpdateClientProfileCommand(
            FirstName: "John",
            LastName: "Doe",
            AddressStreet: "Street 12",
            AddressCity: "Warsaw",
            AddressPostal: "10-122"
        );

        var client = await AuthHelper.CreateClientAsync();
        await _client.ActingAsLoggedUserAsync(client, AuthHelper);

        var response = await _client.PostAsJsonAsync(
            LinkGenerator.GetPathByName(nameof(UpdateClientProfile)),
            command
        );

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = await response.Content.ReadFromJsonAsync<ClientDetailsDto>();

        dto!.Id.Should().NotBeEmpty();
        dto.FirstName.Should().Be(command.FirstName);
        dto.LastName.Should().Be(command.LastName);
        dto.AddressStreet.Should().Be(command.AddressStreet);
        dto.AddressCity.Should().Be(command.AddressCity);
        dto.AddressPostal.Should().Be(command.AddressPostal);
    }
}
