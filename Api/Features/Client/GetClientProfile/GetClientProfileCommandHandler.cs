using Api.Application.Mappers;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Api.Features.Common;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Client.GetClientProfile;

public class GetClientProfileCommandHandler : ICommandHandler<GetClientProfileCommand, ClientDetailsDto>
{
    private readonly UserManager<User> _userManager;

    public GetClientProfileCommandHandler(
        UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ClientDetailsDto> Handle(GetClientProfileCommand command, CancellationToken cancellationToken)
    {
        var client = await _userManager.FindByIdAsync(command.UserId.ToString());

        if (client is null)
        {
            throw new KeyNotFoundException("Client not found");
        }

        return ClientDetailsDtoMapper.MapFromAppUser(client);
    }
}
