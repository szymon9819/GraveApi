using Api.Domain.Entities;

namespace Api.Application.Registration;

public interface IRegistrationEmailService
{
    Task SendEmailConfirmationAsync(User user, CancellationToken cancellationToken);
}
