using System.Text.Json.Serialization;

namespace Api.Common;

public abstract class BaseEntity
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }
}
