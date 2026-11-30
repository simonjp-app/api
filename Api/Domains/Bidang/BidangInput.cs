using System.ComponentModel.DataAnnotations;

namespace Api.Domains;

public sealed class BidangInput
{
    [Required, MaxLength(255)]
    public string? Bidang { get; set; }
}
