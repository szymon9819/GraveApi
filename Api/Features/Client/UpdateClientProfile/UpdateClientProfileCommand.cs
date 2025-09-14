using Api.Features.Common;
using MediatR;

namespace Api.Features.Client.UpdateClientProfile;

public record UpdateClientProfileCommand(
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
) : IRequest<ClientDto>
{
    public Guid UserId { get; set; }
};
