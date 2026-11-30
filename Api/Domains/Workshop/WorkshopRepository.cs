using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Workshop;

public sealed class WorkshopRepository(AppDbContext db)
{
    public Task<List<Workshop>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Workshops
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Workshop?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Workshops
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Workshop?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Workshops.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Workshop entity) => db.Workshops.Add(entity);

    public void Remove(Workshop entity) => db.Workshops.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
