using System.ComponentModel.DataAnnotations.Schema;
using Api.Common;

namespace Api.Features.Bidang;

public sealed class Bidang : BaseEntity
{
    [Column("bidang")]
    public string NamaBidang { get; set; } = string.Empty;
}
