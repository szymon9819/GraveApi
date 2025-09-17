using FluentValidation;

namespace Api.Features.Graves.CreateGrave;

public class CreateGraveValidator : AbstractValidator<CreateGraveCommand>
{
    public CreateGraveValidator()
    {
        RuleFor(x => x.CemeteryId).NotEmpty();
        RuleFor(x => x.Section).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Row).NotEmpty().MaximumLength(10);
        RuleFor(x => x.PlotNumber).NotEmpty().MaximumLength(10);
        RuleFor(x => x.PhotoUrl).MaximumLength(2048)
            .When(x => !string.IsNullOrEmpty(x.PhotoUrl));

        RuleFor(x => x.Latitude).NotEmpty()
            .Must(latitude => latitude >= -90 && latitude <= 90)
            .WithMessage("Latitude must be between -90 and 90.");
        RuleFor(x => x.Longitude).NotEmpty()
            .Must(longitude => longitude >= -180 && longitude <= 180)
            .WithMessage("Longitude must be between -180 and 180.");
    }
}
