using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Coaching;

public sealed class CoachingRepository(AppDbContext db)
{
    public Task<List<Coaching>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Coachings
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Coaching?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Coachings
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Coaching?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Coachings.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Coaching entity) => db.Coachings.Add(entity);

    public void Remove(Coaching entity) => db.Coachings.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
