namespace Api.Features.Common;

public record ClientDetailsDto(
    Guid Id,
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
);
