using Api.Common.CQRS;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Orders.DeleteOrder;

public class DeleteOrderCommandHandler : ICommandHandler<DeleteOrderCommand, bool>
{
    private readonly IAppDbContext _dbContext;

    public DeleteOrderCommandHandler(
        IAppDbContext dbContext
    )
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders.Where(o => o.Id == command.OrderId)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
