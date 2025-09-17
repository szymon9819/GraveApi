using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Client.UpdateClientProfile;

public record UpdateClientProfileCommand(
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
) : ICommand<ClientDetailsDto>
{
    public Guid UserId { get; set; }
};
