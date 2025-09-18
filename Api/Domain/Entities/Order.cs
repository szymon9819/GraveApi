using Api.Common.Data;
using Api.Domain.Enums;

namespace Api.Domain.Entities;

public class Order : IEntity, IOwnedEntity, ISoftDeletable
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid UserId
    {
        get => ClientId;
        set => ClientId = value;
    }

    public Guid? ContractorId { get; set; }
    public Guid GraveId { get; set; }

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
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public DateTime? DeletedOnUtc { get; set; }
    public bool IsDeleted { get; set; }

    public void Start(Guid contractorId, DateTime nowUtc)
    {
        EnsureState(OrderStatus.Pending);
        ContractorId = contractorId;
        StartedUtc = nowUtc;
        Status = OrderStatus.InProgress;
    }

    public void UploadBeforePhoto(string url)
    {
        EnsureState(OrderStatus.InProgress);
        BeforePhotoUrl = url;
    }

    public void Complete(string afterPhotoUrl, DateTime nowUtc)
    {
        EnsureState(OrderStatus.InProgress);
        if (string.IsNullOrWhiteSpace(BeforePhotoUrl))
            throw new InvalidOperationException("Before photo required before completion.");

        AfterPhotoUrl = afterPhotoUrl;
        CompletedUtc = nowUtc;
        Status = OrderStatus.AwaitingCustomerApproval;
        ApprovalDeadlineUtc = nowUtc.AddDays(2);
    }

    public void Approve()
    {
        EnsureState(OrderStatus.AwaitingCustomerApproval);
        Status = OrderStatus.Approved;
        ApprovalDeadlineUtc = null;
    }

    public void Reject()
    {
        EnsureState(OrderStatus.AwaitingCustomerApproval);
        Status = OrderStatus.Rejected;
        ApprovalDeadlineUtc = null;
    }

    public void AutoApproveIfDue(DateTime nowUtc)
    {
        if (Status == OrderStatus.AwaitingCustomerApproval &&
            ApprovalDeadlineUtc.HasValue &&
            nowUtc >= ApprovalDeadlineUtc.Value)
        {
            Status = OrderStatus.Approved;
            ApprovalDeadlineUtc = null;
        }
    }

    private void EnsureState(OrderStatus expected)
    {
        if (Status != expected)
            throw new InvalidOperationException($"Invalid state. Expected {expected}, was {Status}.");
    }
}
