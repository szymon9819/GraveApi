using Api.Domain.Enums;

namespace Api.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid? ContractorId { get; set; }
    public Guid? GraveId { get; set; }
    public Guid? CemeteryId { get; set; }

    public DateTime RequestedAtDateUtc { get; set; }
    public string? Note { get; set; }

    public string? BeforePhotoUrl { get; set; }
    public string? AfterPhotoUrl { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime? StartedUtc { get; private set; }
    public DateTime? CompletedUtc { get; private set; }
    public DateTime? ApprovalDeadlineUtc { get; private set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public AppUser? Client { get; set; }
    public AppUser? Contractor { get; set; }
    public Grave? Grave { get; set; }
    public Cemetery? Cemetery { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
