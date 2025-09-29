using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class ContractorDetailsDtoMapper
{
    public static ContractorDetailsDto MapFromAppUser(User user)
    {
        return new ContractorDetailsDto(
            user.Id,
            user.FirstName!,
            user.LastName!,
            user.AddressStreet!,
            user.AddressCity!,
            user.AddressPostal!
        );
    }
}
