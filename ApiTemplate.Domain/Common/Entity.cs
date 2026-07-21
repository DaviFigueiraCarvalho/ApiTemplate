namespace ApiTemplate.Domain.Common;

public abstract class Entity
{
    public long Id { get; protected set; }
    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; protected set; } = DateTime.UtcNow;

    protected void MarkAsUpdated() => UpdatedAtUtc = DateTime.UtcNow;
}
