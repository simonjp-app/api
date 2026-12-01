using System.ComponentModel.DataAnnotations;
using Api.Common;

namespace Api.Features.MateriPpm;

public sealed class MateriPpm : BaseEntity
{
    public string? NomorSurat { get; set; }
    public string? NamaPemateri { get; set; }
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public string? LinkMateri { get; set; }
    public string? LinkDokumentasi { get; set; }
}
