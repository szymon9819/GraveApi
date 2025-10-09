using Api.Application.Storage;
using Microsoft.Extensions.Options;

namespace Api.Infra.Storage;

internal static class StorageFactory
{
    public static IStorage Create(IServiceProvider sp)
    {
        IOptions<StorageOptions> opts = sp.GetRequiredService<IOptions<StorageOptions>>();

        return opts.Value.Provider switch
        {
            StorageProvider.Local => ActivatorUtilities.CreateInstance<LocalStorage>(sp),
            StorageProvider.AzureBlob => ActivatorUtilities.CreateInstance<AzureBlobStorage>(sp),
            _ => throw new NotSupportedException($"Unknown storage provider: {opts.Value.Provider}")
        };
    }
}
