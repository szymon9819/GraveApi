using Api.Common.CQRS;
using Api.Infra;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Cemeteries.DeleteCemetery;

public class DeleteCemeteryCommandHandler : ICommandHandler<DeleteCemeteryCommand, bool>
{
    IAppDbContext _dbContext;

    public DeleteCemeteryCommandHandler(
        IAppDbContext dbContext
    )
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(DeleteCemeteryCommand request, CancellationToken cancellationToken)
    {
        return await _dbContext.Cemeteries.Where(c => c.Id.Equals(request.CemeteryId))
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
