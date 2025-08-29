using FluentValidation;

namespace Api.Common.Api.Filters;

public class RequestValidationFilter<TRequest> : IEndpointFilter
{
    private readonly ILogger<RequestValidationFilter<TRequest>> _logger;
    private readonly IValidator<TRequest>? _validator;

    public RequestValidationFilter(
        ILogger<RequestValidationFilter<TRequest>> logger,
        IValidator<TRequest>? validator = null)
    {
        _logger = logger;
        _validator = validator;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var requestName = typeof(TRequest).FullName;

        if (_validator is null)
        {
            _logger.LogInformation("{Request}: No validator configured.", requestName);
            return await next(context);
        }

        _logger.LogInformation("{Request}: Validating...", requestName);

        var request = context.Arguments.OfType<TRequest>().First();
        var validationResult = await _validator.ValidateAsync(request, context.HttpContext.RequestAborted);

        if (!validationResult.IsValid)
        {
            _logger.LogWarning("{Request}: Validation failed.", requestName);
            return TypedResults.ValidationProblem(validationResult.ToDictionary());
        }

        _logger.LogInformation("{Request}: Validation succeeded.", requestName);
        return await next(context);
    }
}
