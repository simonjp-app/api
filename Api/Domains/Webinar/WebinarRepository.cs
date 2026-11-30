using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Webinar;

public sealed class WebinarRepository(AppDbContext db)
{
    public Task<List<Webinar>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Webinars
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan).ThenBy(pelatihan => pelatihan.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Webinar?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Webinars
            .AsNoTracking()
            .Include(pelatihan => pelatihan.Pegawai)
            .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<Webinar?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Webinars.FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(Webinar entity) => db.Webinars.Add(entity);

    public void Remove(Webinar entity) => db.Webinars.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
