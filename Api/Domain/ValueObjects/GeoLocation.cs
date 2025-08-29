namespace Api.Domain.ValueObjects;

public sealed record GeoLocation(
    double Latitude,
    double Longitude
)
{
    public override string ToString()
    {
        return $"{Latitude},{Longitude}";
    }
}
