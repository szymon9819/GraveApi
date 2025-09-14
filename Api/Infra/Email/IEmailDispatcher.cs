namespace Api.Infra.Email;

public interface IEmailDispatcher
{
    Task SendAsync(string to, string subject, string htmlBody, string? from = null, CancellationToken ct = default);
}
