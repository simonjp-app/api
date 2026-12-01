using System.ComponentModel.DataAnnotations;
using Api.Common;

namespace Api.Features.PangkatGolongan;

public sealed class PangkatGolongan : BaseEntity
{
    public string Jenjang { get; set; } = string.Empty;
    public string Pangkat { get; set; } = string.Empty;
    public string Golongan { get; set; } = string.Empty;
    public string Ruang { get; set; } = string.Empty;
}
