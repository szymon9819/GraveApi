using Api.Application.Mappers;
using Api.Application.Registration;
using Api.Common.Api.Extension;
using Api.Common.CQRS;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Exceptions;
using Api.Features.Common;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Auth.RegisterClient;

public class CreateClientCommandHandler : ICommandHandler<CreateClientCommand, ClientDetailsDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IRegistrationEmailService _registrationEmailService;

    public CreateClientCommandHandler(
        UserManager<AppUser> userManager,
        IRegistrationEmailService registrationEmailService
    )
    {
        _userManager = userManager;
        _registrationEmailService = registrationEmailService;
    }

    public async Task<ClientDetailsDto> Handle(CreateClientCommand command, CancellationToken cancellationToken)
    {
        if (await _userManager.FindByEmailAsync(command.Email) is not null)
        {
            throw new EmailAlreadyExistsException();
        }

        AppUser user = new AppUser
        {
            Email = command.Email,
            FirstName = command.FirstName,
            LastName = command.LastName,
            UserName = command.LastName + command.FirstName,
            AddressStreet = command.AddressStreet,
            AddressCity = command.AddressCity,
            AddressPostal = command.AddressPostal,
        };

        var createdUser = await _userManager.CreateAsync(user, command.Password);

        if (!createdUser.Succeeded)
        {
            throw new Exception(createdUser.Errors.First().Description);
        }

        await _userManager.AddToRoleAsync(user, RoleCode.Client.GetName());
        await _registrationEmailService.SendEmailConfirmationAsync(user, cancellationToken);

        return ClientDetailsDtoMapper.MapFromAppUser(user);
    }
}
