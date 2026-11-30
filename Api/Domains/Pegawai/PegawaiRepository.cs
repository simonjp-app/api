using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Pegawai;

public sealed class PegawaiRepository(AppDbContext db)
{
    public Task<PegawaiRingkas?> FindAsync(Guid uuid, CancellationToken cancellationToken)
        => db.Pegawais
            .AsNoTracking()
            .FirstOrDefaultAsync(pegawai => pegawai.Uuid == uuid, cancellationToken);
}
