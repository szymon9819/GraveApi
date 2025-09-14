using System.Net;
using System.Net.Http.Json;
using Api.Features.Cemeteries.Common;
using Api.Features.Cemeteries.CreateCemetery;
using Api.IntegrationTests.Utils;
using FluentAssertions;

namespace Api.IntegrationTests.Cemeteries;

public class CreateCemeteryTests : BaseIntegrationTest
{
    private readonly HttpClient _client;

    public CreateCemeteryTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_CreateCemetery_Returns201_And_CemeteryDetails()
    {
        var command = new CreateCemeteryCommand(
            Name: "Central Cemetery",
            City: "Warsaw",
            Country: "Poland",
            PostalCode: "00-001",
            Latitude: 52.2297,
            Longitude: 21.0122,
            Street: "Main St. 123"
        );

        var adminUser = await AuthHelper.CreateAdminAsync();
        await _client.ActingAsLoggedUserAsync(adminUser, AuthHelper);

        var response = await _client.PostAsJsonAsync("/api/cemeteries", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        response.Headers.Location!.ToString()
            .Should().MatchRegex("^/api/cemeteries/[0-9a-fA-F-]{36}$");

        var dto = await response.Content.ReadFromJsonAsync<CemeteryDetailsDto>();

        dto!.Id.Should().NotBeEmpty();
        dto.Name.Should().Be(command.Name);

        dto.Address.Should().NotBeNull();
        dto.Address.Country.Should().Be(command.Country);
        dto.Address.City.Should().Be(command.City);
        dto.Address.PostalCode.Should().Be(command.PostalCode);
        dto.Address.Street.Should().Be(command.Street);

        dto.GeoLocation.Should().NotBeNull();
        dto.GeoLocation!.Latitude.Should().Be(command.Latitude);
        dto.GeoLocation.Longitude.Should().Be(command.Longitude);
    }
}
