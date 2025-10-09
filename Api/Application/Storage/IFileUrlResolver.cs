namespace Api.Application.Storage;

public interface IFileUrlResolver
{
    string ToAbsoluteUrl(string relativePath);
}
