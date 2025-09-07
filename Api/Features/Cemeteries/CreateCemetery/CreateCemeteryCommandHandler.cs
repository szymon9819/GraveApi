using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Api.Features.Cemeteries.Common;
using Api.Infra;
using MediatR;

namespace Api.Features.Cemeteries.CreateCemetery;

public sealed class CreateCemeteryCommandHandler : IRequestHandler<CreateCemeteryCommand, CemeteryDetailsDto>
{
    private readonly IAppDbContext _dbContext;

    public CreateCemeteryCommandHandler(
        IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CemeteryDetailsDto> Handle(CreateCemeteryCommand request, CancellationToken cancellationToken)
    {
        var address = new Address()
        {
            Country = request.Country,
            Street = request.Street,
            City = request.City,
            PostalCode = request.PostalCode
        };

        var cemetery = new Cemetery()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Address = address,
            GeoLocation = new GeoLocation(
                Latitude: request.Latitude,
                Longitude: request.Longitude
            )
        };

        await _dbContext.Cemeteries.AddAsync(cemetery);
        await _dbContext.SaveChangesAsync();

        return new CemeteryDetailsDto(
            Id: cemetery.Id,
            Name: cemetery.Name,
            Address: cemetery.Address,
            GeoLocation: cemetery.GeoLocation
        );
    }
}
