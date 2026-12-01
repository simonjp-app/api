using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Ppm;

public sealed class PpmService(InMemoryStore<Ppm> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Ppm> List() => store.List();

    public Ppm? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Ppm> Create(PpmRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Ppm>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Ppm>.Ok(store.Add(entity));
    }

    public ServiceResult<Ppm> Update(Guid uuid, PpmRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Ppm>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Ppm>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Ppm>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
