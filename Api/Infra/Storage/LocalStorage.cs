using Api.Application.Storage;
using Microsoft.Extensions.Options;

namespace Api.Infra.Storage;

public class LocalStorage : IStorage
{
    private readonly StorageOptions _options;

    public LocalStorage(
        IOptions<StorageOptions> options
    )
    {
        _options = options.Value;
    }

    public async Task<string> SaveAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        string fullPath = Path.Combine(_options.Local.RootPath, path).Replace('\\', '/');
        string? dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        await using FileStream fs = new(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fs, cancellationToken);

        return BuildPublicUrl(path);
    }

    public Task<Stream> GetAsync(string path, CancellationToken cancellationToken)
    {
        string fullPath = Path.Combine(_options.Local.RootPath, path).Replace('\\', '/');
        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        string fullPath = Path.Combine(_options.Local.RootPath, path).Replace('\\', '/');
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string BuildPublicUrl(string path)
    {
        if (!string.IsNullOrWhiteSpace(_options.Local.BaseUrl))
        {
            return $"{_options.Local.BaseUrl!.TrimEnd('/')}/{path.TrimStart('/')}";
        }

        return path.Replace('\\', '/');
    }
}
