using Api.Configuration;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Api.Features.Client.UploadClientAvatar;

public class UploadClientAvatarValidator : AbstractValidator<IFormFile>
{
    public UploadClientAvatarValidator(IOptions<ImageOptions> options)
    {
        ImageOptions cfg = options.Value;

        RuleFor(f => f)
            .NotNull();

        RuleFor(f => f.Length)
            .GreaterThan(0)
            .LessThanOrEqualTo(cfg.MaxFileSizeInBytes)
            .WithMessage($"File size must be between 1 byte and {cfg.MaxFileSizeInMb} MB.");

        RuleFor(f => f.ContentType)
            .Must(ct => cfg.AllowedContentTypes.Contains(ct))
            .WithMessage($"Allowed content types: {string.Join(", ", cfg.AllowedContentTypes)}");
    }
}
