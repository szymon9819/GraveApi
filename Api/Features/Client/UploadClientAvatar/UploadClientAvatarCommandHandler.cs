using Api.Application.Storage;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Client.UploadClientAvatar;

public class UploadClientAvatarCommandHandler : ICommandHandler<UploadClientAvatarCommand, UploadAvatarResultDto>
{
    private readonly UserManager<User> _userManager;
    private readonly IStorage _storage;
    private readonly IFileUrlResolver _urlResolver;

    public UploadClientAvatarCommandHandler(
        UserManager<User> userManager,
        IStorage storage,
        IFileUrlResolver fileUrlResolver
        )
    {
        _userManager = userManager;
        _storage = storage;
        _urlResolver = fileUrlResolver;
    }

    public async Task<UploadAvatarResultDto> Handle(UploadClientAvatarCommand command, CancellationToken cancellationToken)
    {
        User? user = await _userManager.FindByIdAsync(command.UserId.ToString());

        if (user is null)
        {
            throw new InvalidOperationException($"User with id {command.UserId} not found.");
        }

        var extension = Path.GetExtension(command.File.FileName);
        var safeExt = string.IsNullOrWhiteSpace(extension) ? ".jpg" : extension;
        var path = $"{user.Id:N}/avatar/{Guid.NewGuid():N}{safeExt}";

        await using var stream = command.File.OpenReadStream();
        string url = await _storage.SaveAsync(stream, path, cancellationToken);

        user.AvatarUrl = url;
        await _userManager.UpdateAsync(user);

        return new UploadAvatarResultDto(_urlResolver.ToAbsoluteUrl(url));
    }
}
