using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Grave
{
    public Guid Id { get; set; }
    public Guid CemeteryId { get; set; }

    public string Section { get; set; } = "";
    public string Row { get; set; } = "";
    public string PlotNumber { get; set; } = "";

    public string? BestPhotoUrl { get; set; }

    public GeoLocation? Location { get; set; }  
    
    public Cemetery Cemetery { get; set; } = default!;
    public ICollection<Correction> Corrections { get; set; } = new List<Correction>();
}