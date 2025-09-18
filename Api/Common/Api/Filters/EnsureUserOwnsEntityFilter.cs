using Api.Common.Api.Extension;
using Api.Common.Data;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Common.Api.Filters;

public class EnsureUserOwnsEntityFilter<TRequest, TEntity> : IEndpointFilter
    where TEntity : class, IEntity, IOwnedEntity
{
    private readonly AppDbContext _dbContext;
    private readonly Func<TRequest, Guid> _entityIdSelector;

    public EnsureUserOwnsEntityFilter(
        AppDbContext dbContext,
        Func<TRequest, Guid> entityIdSelector
    )
    {
        _dbContext = dbContext;
        _entityIdSelector = entityIdSelector;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().Single();

        var cancellationToken = context.HttpContext.RequestAborted;
        var userId = context.HttpContext.User.GetUserId();
        var id = _entityIdSelector(request);


        var entity = await _dbContext
            .Set<TEntity>()
            .Where(x => x.Id == id)
            .Select(x => new Entity(x.Id, x.UserId))
            .SingleOrDefaultAsync(cancellationToken);

        return entity switch
        {
            null => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: $"{typeof(TEntity).Name} with id {id} was not found."
            ),
            _ when entity.UserId != userId => TypedResults.Forbid(),
            _ => await next(context)
        };
    }

    private record Entity(Guid Id, Guid UserId);
}
