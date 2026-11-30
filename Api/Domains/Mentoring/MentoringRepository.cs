using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Mentoring;

public sealed class MentoringRepository(AppDbContext db)
{
    public Task<List<Mentoring>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Mentorings
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Mentoring?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Mentorings
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Mentoring?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Mentorings.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Mentoring entity) => db.Mentorings.Add(entity);

    public void Remove(Mentoring entity) => db.Mentorings.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
