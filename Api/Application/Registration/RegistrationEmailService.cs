using System.Text;
using System.Text.Encodings.Web;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace Api.Application.Registration;

public class RegistrationEmailService : IRegistrationEmailService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailSender<AppUser> _emailSender;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public RegistrationEmailService(
        UserManager<AppUser> userManager,
        IEmailSender<AppUser> emailSender,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task SendEmailConfirmationAsync(AppUser user, CancellationToken cancellationToken)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        //todo change to use _linkGenerator
        var http = _httpContextAccessor.HttpContext ?? throw new InvalidOperationException("No HttpContext available");

        var url =
            $"{http.Request.Scheme}://{http.Request.Host}/api/auth/confirmEmail?userId={user.Id}&code={encodedToken}";

        await _emailSender.SendConfirmationLinkAsync(
            user,
            user.Email!,
            HtmlEncoder.Default.Encode(url)
        );
    }
}
