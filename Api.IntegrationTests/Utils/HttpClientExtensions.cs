using System.Net.Http.Headers;
using Api.Domain.Entities;

namespace Api.IntegrationTests.Utils;

public static class HttpClientExtensions
{
    public static async Task<HttpClient> ActingAsLoggedUserAsync(
        this HttpClient client,
        AppUser user,
        TestAuthHelper<AppUser, Guid> authHelper,
        CancellationToken ct = default)
    {
        var (accessToken, refreshToken) = await authHelper.GetTokensAsync(user, ct);

        client.DefaultRequestHeaders.Authorization = null;

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        return client;
    }

    public static void UseBearer(HttpClient client, string token) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
}
