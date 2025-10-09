using Api.Application.Storage.Options;

namespace Api.Application.Storage;

public class StorageOptions
{
    public required StorageProvider Provider { get; init; }
    public LocalOptions Local { get; init; } = new();
    public AzureBlobOptions AzureBlob { get; init; } = new();
}
