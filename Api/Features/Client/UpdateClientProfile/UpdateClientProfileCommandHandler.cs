using Api.Common.CQRS;
using Api.Domain.Entities;
using Api.Features.Common;
using Api.Infra;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Client.UpdateClientProfile;

public class UpdateClientProfileCommandHandler : ICommandHandler<UpdateClientProfileCommand, ClientDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAppDbContext _dbContext;

    public UpdateClientProfileCommandHandler(
        UserManager<AppUser> userManager,
        IAppDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<ClientDto> Handle(UpdateClientProfileCommand request, CancellationToken cancellationToken)
    {
        var client = await _userManager.FindByIdAsync(request.UserId.ToString());

        if (client is null)
        {
            throw new KeyNotFoundException("Client not found");
        }

        client.FirstName = request.FirstName;
        client.LastName = request.LastName;
        client.AddressStreet = request.AddressStreet;
        client.AddressCity = request.AddressCity;
        client.AddressPostal = request.AddressPostal;

        await _userManager.UpdateAsync(client);

        return new ClientDto(
            client.Id,
            client.FirstName,
            client.LastName,
            client.AddressStreet,
            client.AddressCity,
            client.AddressPostal
        );
    }
}
