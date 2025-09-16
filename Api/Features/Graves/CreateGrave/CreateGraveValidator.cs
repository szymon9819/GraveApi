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

        RuleFor(x => new { x.Longitude, x.Latitude })
            .Must(coords =>
            {
                if (coords.Longitude.HasValue && coords.Latitude.HasValue)
                {
                    return false;
                }

                if (!coords.Longitude.HasValue && !coords.Latitude.HasValue)
                {
                    return true;
                }

                return coords.Longitude >= -180 && coords.Longitude <= 180 &&
                       coords.Latitude >= -90 && coords.Latitude <= 90;
            })
            .WithMessage("Both Longitude and Latitude must be provided together and within valid ranges.");
    }
}
