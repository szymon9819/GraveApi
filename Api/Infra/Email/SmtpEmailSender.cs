using System.Net;
using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Api.Infra.Email;

public sealed class SmtpEmailSender : IEmailSender<AppUser>
{
    private readonly IEmailDispatcher _emailDispatcher;

    public SmtpEmailSender(IEmailDispatcher emailDispatcher)
    {
        _emailDispatcher = emailDispatcher;
    }

    // todo add engine for templates and convert it to templates
    public async Task SendConfirmationLinkAsync(AppUser user, string email, string confirmationLink)
    {
        var subject = "Confirm your email";
        var html = $"""
                        <p>Hi {WebUtility.HtmlEncode(user.UserName)}!</p>
                        <p>Please confirm your account by <a href="{confirmationLink}">clicking here</a>.</p>
                    """;

        await _emailDispatcher.SendAsync(email, subject, html);
    }

    public async Task SendPasswordResetLinkAsync(AppUser user, string email, string resetLink)
    {
        var subject = "Reset your password";
        var html = $"""
                        <p>Hi {WebUtility.HtmlEncode(user.UserName)}!</p>
                        <p>You can reset your password by <a href="{resetLink}">clicking here</a>.</p>
                    """;

        await _emailDispatcher.SendAsync(email, subject, html);
    }

    public async Task SendPasswordResetCodeAsync(AppUser user, string email, string resetCode)
    {
        var subject = "Password reset code";
        var html = $"""
                        <p>Hi {WebUtility.HtmlEncode(user.UserName)}!</p>
                        <p>Your password reset code is:</p>
                        <h2 style="letter-spacing:2px">{WebUtility.HtmlEncode(resetCode)}</h2>
                    """;

        await _emailDispatcher.SendAsync(email, subject, html);
    }
}
