namespace Api.Application.Storage.Options;

public sealed class AzureBlobOptions
{
    public string ConnectionString { get; init; } = string.Empty;
    public string ContainerName { get; init; } = string.Empty;
    public string? BaseUrl { get; init; }
}
