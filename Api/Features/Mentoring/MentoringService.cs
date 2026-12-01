using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Mentoring;

public sealed class MentoringService(InMemoryStore<Mentoring> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Mentoring> List() => store.List();

    public Mentoring? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Mentoring> Create(MentoringRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Mentoring>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Mentoring>.Ok(store.Add(entity));
    }

    public ServiceResult<Mentoring> Update(Guid uuid, MentoringRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Mentoring>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Mentoring>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Mentoring>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
