using Api.Domain.Enums;

namespace Api.Features.Common;

public record OrderDto(
    Guid Id,
    Guid ClientId,
    Guid GraveId,
    DateTime RequestedAtDateUtc,
    string? Note,
    string? BeforePhotoUrl,
    string? AfterPhotoUrl,
    OrderStatus Status,
    DateTime? StartedUtc,
    DateTime? CompletedUtc,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<OrderItemDto> Items
    );
