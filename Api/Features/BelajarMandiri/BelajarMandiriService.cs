using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.BelajarMandiri;

public sealed class BelajarMandiriService(InMemoryStore<BelajarMandiri> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<BelajarMandiri> List() => store.List();

    public BelajarMandiri? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<BelajarMandiri> Create(BelajarMandiriRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<BelajarMandiri>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<BelajarMandiri>.Ok(store.Add(entity));
    }

    public ServiceResult<BelajarMandiri> Update(Guid uuid, BelajarMandiriRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<BelajarMandiri>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<BelajarMandiri>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<BelajarMandiri>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
