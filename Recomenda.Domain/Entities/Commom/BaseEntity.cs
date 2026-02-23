namespace Recomenda.Domain.Entities.Commom;

public class BaseEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public bool IsActive { get; protected set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

}