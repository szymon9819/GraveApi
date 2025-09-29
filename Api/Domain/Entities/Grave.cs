using Api.Common.Data;
using Api.Domain.Enums;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Grave : IEntity
{
    public Guid Id { get; set; }
    public Guid CemeteryId { get; set; }

    public string Section { get; set; } = "";
    public string Row { get; set; } = "";
    public string PlotNumber { get; set; } = "";
    public GeoLocation Location { get; set; } = default!;
    public GraveApprovalStatus ApprovalStatus { get; set; } = GraveApprovalStatus.Pending;
    public string? BestPhotoUrl { get; set; }

    public Cemetery Cemetery { get; set; } = default!;
    public ICollection<Correction> Corrections { get; } = new List<Correction>();
    public ICollection<Order> Orders { get; } = new List<Order>();
}
