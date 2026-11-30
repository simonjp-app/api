using System.ComponentModel.DataAnnotations;

namespace Api.Domains;

public sealed class JenisPelatihanInput
{
    [Required, MaxLength(255)]
    public string? JenisPelatihan { get; set; }
}
