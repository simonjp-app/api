namespace Api.Common;

public abstract class BaseEntity
{
    public long Id { get; set; }

    public Guid Uuid { get; set; }
}
