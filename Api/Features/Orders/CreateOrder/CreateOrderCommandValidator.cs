using FluentValidation;

namespace Api.Features.Orders.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.GraveId)
            .NotEmpty();

        RuleFor(x => x.RequestedAtDateUtc)
            .NotEmpty()
            .Must(d => d > DateTime.UtcNow)
            .WithMessage("RequestedAtDateUtc cannot be in the future.");

        RuleFor(x => x.Note)
            .MaximumLength(2000);

        RuleFor(x => x.Items)
            .NotNull()
            .NotEmpty();

        RuleForEach(x => x.Items)
            .SetValidator(new OrderItemDtoValidator());
    }

    public sealed class OrderItemDtoValidator : AbstractValidator<OrderItemDto>
    {
        public OrderItemDtoValidator()
        {
            RuleFor(i => i.ServiceCode)
                .IsInEnum()
                .WithMessage("Invalid service code.");

            RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}
