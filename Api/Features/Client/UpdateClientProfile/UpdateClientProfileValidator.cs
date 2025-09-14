using FluentValidation;

namespace Api.Features.Client.UpdateClientProfile;

public class UpdateClientProfileValidator : AbstractValidator<UpdateClientProfileCommand>
{
    public UpdateClientProfileValidator()
    {
        RuleFor(request => request.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.AddressStreet)
            .MaximumLength(255);

        RuleFor(request => request.AddressCity)
            .MaximumLength(100);

        RuleFor(request => request.AddressPostal)
            .MaximumLength(20);
    }
}
