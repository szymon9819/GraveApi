namespace Api.Features.Common;

public record ClientDetailsDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
);
