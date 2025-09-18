namespace Api.Features.Common;

public record ContractorDetailsDto(
    Guid Id,
    string FirstName,
    string LastName,
    string AddressStreet,
    string AddressCity,
    string AddressPostal
);
