using Api.Common.CQRS;
using Api.Features.Cemeteries.Common;

namespace Api.Features.Cemeteries.CreateCemetery;

public record CreateCemeteryCommand(
    string Name,
    string City,
    string Country,
    string PostalCode,
    double Latitude,
    double Longitude,
    string? Street
) : ICommand<CemeteryDetailsDto>;
