using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Bidang;

public sealed class BidangRepository(AppDbContext db)
{
    public Task<List<Bidang>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Bidangs
            .AsNoTracking()
            .OrderBy(bidang => bidang.NamaBidang)
            .ToListAsync(cancellationToken);
    }

    public Task<Bidang?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Bidangs
            .AsNoTracking()
            .FirstOrDefaultAsync(bidang => bidang.Uuid == uuid, cancellationToken);
    }

    public Task<Bidang?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Bidangs.FirstOrDefaultAsync(bidang => bidang.Uuid == uuid, cancellationToken);
    }

    public void Add(Bidang entity) => db.Bidangs.Add(entity);

    public void Remove(Bidang entity) => db.Bidangs.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
