using Api.Domain.Entities;
using Api.Features.Common;

namespace Api.Application.Mappers;

public static class ClientDetailsDtoMapper
{
    public static ClientDetailsDto MapFromAppUser(User user)
    {
        return new ClientDetailsDto(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            user.AddressStreet,
            user.AddressCity,
            user.AddressPostal
        );
    }
}
