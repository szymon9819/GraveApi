using Api.Domain.Enums;

namespace Api.Features.Common;

public record OrderDetailDto(
    Guid Id,
    Guid GraveId,
    DateTime RequestedAtDateUtc,
    string? Note,
    string? BeforePhotoUrl,
    string? AfterPhotoUrl,
    OrderStatus Status,
    DateTime? StartedUtc,
    DateTime? CompletedUtc,
    DateTime CreatedAtUtc,
    ClientDetailsDto Client,
    ContractorDetailsDto? Contractor,
    GraveDetailsDto Grave,
    IReadOnlyCollection<OrderItemDto> Items
);
