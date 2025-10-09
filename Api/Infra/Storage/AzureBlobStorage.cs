using Api.Application.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;

namespace Api.Infra.Storage;

public sealed class AzureBlobStorage : IStorage
{
    private readonly StorageOptions _options;
    private readonly BlobContainerClient _containerClient;

    public AzureBlobStorage(
        IOptions<StorageOptions> options
        )
    {
        _options = options.Value;

        _containerClient = new(
            options.Value.AzureBlob.ConnectionString,
            options.Value.AzureBlob.ContainerName
        );
    }

    public async Task<string> SaveAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        await _containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: cancellationToken);

        BlobClient blob = _containerClient.GetBlobClient(path);
        await blob.UploadAsync(content, overwrite: true, cancellationToken);

        return BuildPublicUrl(path, blob);
    }

    public async Task<Stream> GetAsync(string path, CancellationToken cancellationToken)
    {
        BlobClient blob = _containerClient.GetBlobClient(path);
        var response = await blob.DownloadStreamingAsync(cancellationToken: cancellationToken);
        return response.Value.Content;
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        BlobClient blob = _containerClient.GetBlobClient(path);
        return blob.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: cancellationToken);
    }

    private string BuildPublicUrl(string path, BlobClient blob)
    {
        if (!string.IsNullOrWhiteSpace(_options.AzureBlob.BaseUrl))
        {
            return $"{_options.AzureBlob.BaseUrl!.TrimEnd('/')}/{path.TrimStart('/')}";
        }

        return blob.Uri.ToString();
    }
}
