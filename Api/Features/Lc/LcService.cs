using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Lc;

public sealed class LcService(InMemoryStore<Lc> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Lc> List() => store.List();

    public Lc? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Lc> Create(LcRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Lc>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Lc>.Ok(store.Add(entity));
    }

    public ServiceResult<Lc> Update(Guid uuid, LcRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Lc>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Lc>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Lc>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
