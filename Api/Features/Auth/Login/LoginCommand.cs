using Api.Common.CQRS;

namespace Api.Features.Auth.Login;

public record LoginCommand(
    String Email,
    String Password
) : ICommand<LoginResultDto?>;
