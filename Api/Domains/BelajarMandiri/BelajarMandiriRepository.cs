using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.BelajarMandiri;

public sealed class BelajarMandiriRepository(AppDbContext db)
{
    public Task<List<BelajarMandiri>> ListAsync(CancellationToken cancellationToken)
    {
        return db.BelajarMandiris
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<BelajarMandiri?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.BelajarMandiris
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<BelajarMandiri?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.BelajarMandiris.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(BelajarMandiri entity) => db.BelajarMandiris.Add(entity);

    public void Remove(BelajarMandiri entity) => db.BelajarMandiris.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
