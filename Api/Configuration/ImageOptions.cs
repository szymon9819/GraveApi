namespace Api.Configuration;

public sealed class ImageOptions
{
    public string[] AllowedContentTypes { get; init; } = ["image/jpeg", "image/png", "image/webp"];
    public int MaxFileSizeInMb { get; init; } = 5;

    public long MaxFileSizeInBytes => MaxFileSizeInMb * 1024 * 1024;
}
