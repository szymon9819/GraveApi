using Api.Application.Storage;
using Microsoft.Extensions.Options;

namespace Api.Infra.Storage;

public sealed class FileUrlResolver : IFileUrlResolver
{
    private readonly StorageOptions _options;
    private readonly IHttpContextAccessor _http;

    public FileUrlResolver(
        IOptions<StorageOptions> options,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _options = options.Value;
        _http = httpContextAccessor;
    }

    public string ToAbsoluteUrl(string relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
        {
            return string.Empty;
        }

        return _options.Provider switch
        {
            StorageProvider.Local => BuildLocalAbsolute(relativeUrl),
            StorageProvider.AzureBlob => BuildAzureAbsolute(relativeUrl),
            _ => relativeUrl
        };
    }

    private string BuildLocalAbsolute(string relativeUrl)
    {
        string path = relativeUrl.StartsWith("/", StringComparison.Ordinal)
            ? relativeUrl
            : $"/uploads/{relativeUrl}";

        var request = _http.HttpContext?.Request;
        if (request is null)
        {
            return path;
        }

        string host = request.Host.HasValue ? request.Host.Value : "localhost";
        string scheme = request.Scheme;

        return $"{scheme}://{host}{path}";
    }

    private string BuildAzureAbsolute(string relativeUrl)
    {
        if (!string.IsNullOrWhiteSpace(_options.AzureBlob.BaseUrl))
        {
            return $"{_options.AzureBlob.BaseUrl!.TrimEnd('/')}/{relativeUrl.TrimStart('/')}";
        }

        string account = ExtractAccountName(_options.AzureBlob.ConnectionString);
        string container = _options.AzureBlob.ContainerName.Trim('/');
        return $"https://{account}.blob.core.windows.net/{container}/{relativeUrl.TrimStart('/')}";
    }

    private static string ExtractAccountName(string connectionString)
    {
        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.StartsWith("AccountName=", StringComparison.OrdinalIgnoreCase))
            {
                return part[(part.IndexOf('=') + 1)..];
            }
        }

        return "unknown";
    }
}
