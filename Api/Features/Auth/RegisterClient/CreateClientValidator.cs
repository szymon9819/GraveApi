using FluentValidation;

namespace Api.Features.Auth.RegisterClient;

public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.Email).EmailAddress().NotEmpty();

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");

        RuleFor(x => x.FirstName).MaximumLength(80).NotEmpty();
        RuleFor(x => x.LastName).MaximumLength(80).NotEmpty();
        RuleFor(x => x.AddressStreet).MaximumLength(250).NotEmpty();
        RuleFor(x => x.AddressCity).MaximumLength(100).NotEmpty();
        RuleFor(x => x.AddressPostal).MaximumLength(10).NotEmpty();
    }
}
