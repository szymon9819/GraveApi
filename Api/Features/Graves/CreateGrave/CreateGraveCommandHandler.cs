using Api.Common.CQRS;
using Api.Domain.ValueObjects;
using Api.Features.Common;
using Api.Infra;

namespace Api.Features.Graves.CreateGrave;

public class CreateGraveCommandHandler : ICommandHandler<CreateGraveCommand, GraveDetailsDto>
{
    private readonly IAppDbContext _dbContext;

    public CreateGraveCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GraveDetailsDto> Handle(CreateGraveCommand command, CancellationToken cancellationToken)
    {
        if (_dbContext.Cemeteries.FirstOrDefault(c => c.Id == command.CemeteryId) == null)
        {
            throw new Exception("Cemetery not found");
        }

        var grave = new Domain.Entities.Grave
        {
            Id = Guid.NewGuid(),
            CemeteryId = command.CemeteryId,
            Section = command.Section,
            Row = command.Row,
            PlotNumber = command.PlotNumber,
            Location = new GeoLocation(command.Longitude, command.Latitude),
            BestPhotoUrl = command.PhotoUrl
        };

        await _dbContext.Graves.AddAsync(grave, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GraveDetailsDto(
            grave.Id,
            grave.CemeteryId,
            grave.Section,
            grave.Row,
            grave.PlotNumber,
            grave.Location,
            grave.BestPhotoUrl
        );
    }
}
