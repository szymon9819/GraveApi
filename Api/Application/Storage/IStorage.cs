namespace Api.Application.Storage;

public interface IStorage
{
    Task<string> SaveAsync(Stream content, string path, CancellationToken cancellationToken);
    Task<Stream> GetAsync(string path, CancellationToken cancellationToken);
    Task DeleteAsync(string path, CancellationToken cancellationToken);
}
