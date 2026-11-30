using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Lc;

public sealed class LcRepository(AppDbContext db)
{
    public Task<List<Lc>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Lcs
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Lc?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Lcs
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Lc?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Lcs.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Lc entity) => db.Lcs.Add(entity);

    public void Remove(Lc entity) => db.Lcs.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
