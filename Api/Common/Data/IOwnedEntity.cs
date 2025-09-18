namespace Api.Common.Data;

public interface IOwnedEntity
{
    Guid UserId { get; set; }
}
