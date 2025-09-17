using Api.Domain.Entities;

namespace Api.Application.Registration;

public interface IRegistrationEmailService
{
    Task SendEmailConfirmationAsync(AppUser user, CancellationToken cancellationToken);
}
