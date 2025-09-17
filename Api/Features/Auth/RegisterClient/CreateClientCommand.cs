using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Auth.RegisterClient;

public record CreateClientCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
    ) : ICommand<ClientDetailsDto>;
