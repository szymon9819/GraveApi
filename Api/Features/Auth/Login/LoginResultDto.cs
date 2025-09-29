namespace Api.Features.Auth.Login;

public record LoginResultDto(
    String accessToken,
    String refreshToken
);
