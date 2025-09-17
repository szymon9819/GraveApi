using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class ClientDetailsDtoMapper
{
    public static ClientDetailsDto MapFromAppUser(AppUser appUser)
    {
        return new ClientDetailsDto(
            appUser.Id,
            appUser.FirstName!,
            appUser.LastName!,
            appUser.AddressStreet!,
            appUser.AddressCity!,
            appUser.AddressPostal!
        );
    }
}
