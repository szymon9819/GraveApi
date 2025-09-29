using Api.Common.Data;
using Api.Domain.Enums;

namespace Api.Domain.Entities;

public class Correction : IEntity
{
    public Guid Id { get; set; }
    public Guid GraveId { get; set; }
    public Guid SubmittedByUserId { get; set; }

    public string Reason { get; set; } = default!;
    public string PayloadJson { get; set; } = default!;

    public CorrectionStatus Status { get; set; } = CorrectionStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Grave Grave { get; set; } = null!;
}
