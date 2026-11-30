using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Ppm;

public sealed class PpmRepository(AppDbContext db)
{
    public Task<List<Ppm>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Ppms
            .AsNoTracking()
            .Include(ppm => ppm.Pegawai)
            .OrderByDescending(ppm => ppm.TanggalPelaksanaan).ThenBy(ppm => ppm.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Ppm?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Ppms
            .AsNoTracking()
            .Include(ppm => ppm.Pegawai)
            .FirstOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);
    }

    public Task<Ppm?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Ppms.FirstOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);
    }

    public void Add(Ppm entity) => db.Ppms.Add(entity);

    public void Remove(Ppm entity) => db.Ppms.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
