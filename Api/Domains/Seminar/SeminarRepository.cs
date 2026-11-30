using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Seminar;

public sealed class SeminarRepository(AppDbContext db)
{
    public Task<List<Seminar>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Seminars
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Seminar?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Seminars
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Seminar?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Seminars.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Seminar entity) => db.Seminars.Add(entity);

    public void Remove(Seminar entity) => db.Seminars.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
