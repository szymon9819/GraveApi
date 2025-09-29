using Api.Infra.Validators;
using FluentValidation;

namespace Api.Features.Auth.RegisterClient;

public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.Email).EmailAddress().NotEmpty();

        RuleFor(x => x.Password).ValidPassword();

        RuleFor(x => x.FirstName).MaximumLength(80).NotEmpty();
        RuleFor(x => x.LastName).MaximumLength(80).NotEmpty();
        RuleFor(x => x.AddressStreet).MaximumLength(250).NotEmpty();
        RuleFor(x => x.AddressCity).MaximumLength(100).NotEmpty();
        RuleFor(x => x.AddressPostal).MaximumLength(10).NotEmpty();
    }
}
