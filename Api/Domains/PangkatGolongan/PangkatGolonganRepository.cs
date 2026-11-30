using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.PangkatGolongan;

public sealed class PangkatGolonganRepository(AppDbContext db)
{
    public Task<List<PangkatGolongan>> ListAsync(CancellationToken cancellationToken)
    {
        return db.PangkatGolongans
            .AsNoTracking()
            .OrderBy(pangkatGolongan => pangkatGolongan.Jenjang).ThenBy(pangkatGolongan => pangkatGolongan.Golongan).ThenBy(pangkatGolongan => pangkatGolongan.Ruang)
            .ToListAsync(cancellationToken);
    }

    public Task<PangkatGolongan?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.PangkatGolongans
            .AsNoTracking()
            .FirstOrDefaultAsync(pangkatGolongan => pangkatGolongan.Uuid == uuid, cancellationToken);
    }

    public Task<PangkatGolongan?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.PangkatGolongans.FirstOrDefaultAsync(pangkatGolongan => pangkatGolongan.Uuid == uuid, cancellationToken);
    }

    public void Add(PangkatGolongan entity) => db.PangkatGolongans.Add(entity);

    public void Remove(PangkatGolongan entity) => db.PangkatGolongans.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
