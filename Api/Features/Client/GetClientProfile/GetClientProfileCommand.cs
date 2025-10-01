using Api.Common.CQRS;
using Api.Features.Common;

namespace Api.Features.Client.GetClientProfile;

public record GetClientProfileCommand(
    Guid UserId
) : ICommand<ClientDetailsDto>;
