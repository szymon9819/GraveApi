namespace Api.Features.Common;

public record ClientDto(
    Guid Id,
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
);
