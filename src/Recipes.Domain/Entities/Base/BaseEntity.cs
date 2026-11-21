using System.ComponentModel.DataAnnotations;

namespace Recipes.Domain.Entities.Base;

public abstract class BaseEntity
{
    [Key] public int Id { get; protected init; }
    public Guid Uuid { get; protected init; } = Guid.CreateVersion7();
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public void Disable()
    {
        DeletedAt = DateTime.UtcNow;
    }

    public void SetCreatedAt()
    {
        CreatedAt = DateTime.UtcNow;
    }

    public void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}