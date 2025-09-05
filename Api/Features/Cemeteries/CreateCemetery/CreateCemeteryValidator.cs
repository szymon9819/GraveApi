using FluentValidation;

namespace Api.Features.Cemeteries.CreateCemetery;

public class CreateCemeteryValidator : AbstractValidator<CreateCemeteryCommand>
{
    public CreateCemeteryValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.City)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.Country)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.PostalCode)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.Latitude)
            .NotEmpty();

        RuleFor(request => request.Longitude)
            .NotEmpty();

        RuleFor(request => request.Street)
            .MaximumLength(255);
    }
}
