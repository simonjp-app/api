using System.ComponentModel.DataAnnotations;

namespace Api.Domains.Bidang;

public sealed class BidangInput
{
    [Required, MaxLength(255)]
    public string? Bidang { get; set; }
}
