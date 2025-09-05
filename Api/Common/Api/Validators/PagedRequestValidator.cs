using Api.Common.Api.Requests;
using FluentValidation;

namespace Api.Common.Api.Validators;

public class PagedRequestValidator<T> : AbstractValidator<T> where T : IPagedRequest
{
    public PagedRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1)
            .NotNull();

        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(IPagedRequest.MaxPageSize)
            .NotNull();
    }
}
