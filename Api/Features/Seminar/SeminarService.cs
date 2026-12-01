using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Seminar;

public sealed class SeminarService(InMemoryStore<Seminar> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Seminar> List() => store.List();

    public Seminar? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Seminar> Create(SeminarRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Seminar>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Seminar>.Ok(store.Add(entity));
    }

    public ServiceResult<Seminar> Update(Guid uuid, SeminarRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Seminar>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Seminar>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Seminar>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
