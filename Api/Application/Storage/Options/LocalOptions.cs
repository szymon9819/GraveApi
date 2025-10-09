namespace Api.Application.Storage.Options;

public sealed class LocalOptions
{
    public string RootPath { get; init; } = "storage/uploads";
    public string? BaseUrl { get; init; }
}
