using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Domains.Diklat;

public sealed class DiklatRepository(AppDbContext db)
{
    public Task<List<Diklat>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Diklats
            .AsNoTracking()
            .Include(diklat => diklat.Pegawai)
            .Include(diklat => diklat.JenisPelatihan)
            .OrderByDescending(diklat => diklat.DariTanggalPelaksanaan).ThenBy(diklat => diklat.Uuid)
            .ToListAsync(cancellationToken);
    }

    public Task<Diklat?> GetAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Diklats
            .AsNoTracking()
            .Include(diklat => diklat.Pegawai)
            .Include(diklat => diklat.JenisPelatihan)
            .FirstOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);
    }

    public Task<Diklat?> FindAsync(Guid uuid, CancellationToken cancellationToken)
    {
        return db.Diklats.FirstOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);
    }

    public void Add(Diklat entity) => db.Diklats.Add(entity);

    public void Remove(Diklat entity) => db.Diklats.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
