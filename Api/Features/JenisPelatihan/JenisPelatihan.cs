using System.ComponentModel.DataAnnotations.Schema;
using Api.Common;

namespace Api.Features.JenisPelatihan;

public sealed class JenisPelatihan : BaseEntity
{
    [Column("jenis_pelatihan")]
    public string NamaJenisPelatihan { get; set; } = string.Empty;
}
