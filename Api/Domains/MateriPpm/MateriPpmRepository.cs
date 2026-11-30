using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.MateriPpm;

public sealed class MateriPpmRepository(AppDbContext db)
{
    public Task<List<MateriPpm>> ListAsync(CancellationToken cancellationToken)
    {
        return db.MateriPpms
            .AsNoTracking()
            .OrderByDescending(materiPpm => materiPpm.TanggalPelaksanaan).ThenBy(materiPpm => materiPpm.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<MateriPpm?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.MateriPpms
            .AsNoTracking()
            .FirstOrDefaultAsync(materiPpm => materiPpm.Uuid == uuid, cancellationToken);
    }

    public Task<MateriPpm?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.MateriPpms.FirstOrDefaultAsync(materiPpm => materiPpm.Uuid == uuid, cancellationToken);
    }

    public void Add(MateriPpm entity) => db.MateriPpms.Add(entity);

    public void Remove(MateriPpm entity) => db.MateriPpms.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
