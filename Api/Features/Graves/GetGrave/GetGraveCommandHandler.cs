using Api.Features.Common;
using Api.Infra;
using MediatR;

namespace Api.Features.Graves.GetGrave;

public class GetGraveCommandHandler : IRequestHandler<GetGraveCommand, GraveDetailsDto?>
{
    private readonly IAppDbContext _dbContext;

    public GetGraveCommandHandler(
        IAppDbContext dbContext
    )
    {
        _dbContext = dbContext;
    }

    public async Task<GraveDetailsDto?> Handle(GetGraveCommand request, CancellationToken cancellationToken)
    {
        var grave = await _dbContext.Graves.FindAsync(request.GraveId);

        if (grave == null)
        {
            return null;
        }

        return new GraveDetailsDto(
            Id: grave.Id,
            CemeteryId: grave.CemeteryId,
            Section: grave.Section,
            Row: grave.Row,
            PlotNumber: grave.PlotNumber,
            PhotoUrl: grave.BestPhotoUrl,
            Location: grave.Location
        );
    }
}
