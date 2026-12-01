using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Workshop;

public sealed class WorkshopService(InMemoryStore<Workshop> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Workshop> List() => store.List();

    public Workshop? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Workshop> Create(WorkshopRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Workshop>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Workshop>.Ok(store.Add(entity));
    }

    public ServiceResult<Workshop> Update(Guid uuid, WorkshopRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Workshop>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Workshop>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Workshop>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
