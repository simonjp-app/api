using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.JenisPelatihan;

public sealed class JenisPelatihanRepository(AppDbContext db)
{
    public Task<List<JenisPelatihan>> ListAsync(CancellationToken cancellationToken)
    {
        return db.JenisPelatihans
            .AsNoTracking()
            .OrderBy(jenisPelatihan => jenisPelatihan.NamaJenisPelatihan)
            .ToListAsync(cancellationToken);
    }

    public Task<JenisPelatihan?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.JenisPelatihans
            .AsNoTracking()
            .FirstOrDefaultAsync(jenisPelatihan => jenisPelatihan.Uuid == uuid, cancellationToken);
    }

    public Task<JenisPelatihan?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.JenisPelatihans.FirstOrDefaultAsync(jenisPelatihan => jenisPelatihan.Uuid == uuid, cancellationToken);
    }

    public void Add(JenisPelatihan entity) => db.JenisPelatihans.Add(entity);

    public void Remove(JenisPelatihan entity) => db.JenisPelatihans.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
