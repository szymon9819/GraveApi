using Api.Common.CQRS;

namespace Api.Features.Client.UploadClientAvatar;

public record UploadClientAvatarCommand(
    Guid UserId,
    IFormFile File
) : ICommand<UploadAvatarResultDto>;
