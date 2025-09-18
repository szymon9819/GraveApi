using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class ContractorDetailsDtoMapper
{
    public static ContractorDetailsDto MapFromAppUser(AppUser appUser)
    {
        return new ContractorDetailsDto(
            appUser.Id,
            appUser.FirstName!,
            appUser.LastName!,
            appUser.AddressStreet!,
            appUser.AddressCity!,
            appUser.AddressPostal!
        );
    }
}
