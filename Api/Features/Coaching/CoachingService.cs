using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Coaching;

public sealed class CoachingService(InMemoryStore<Coaching> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Coaching> List() => store.List();

    public Coaching? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Coaching> Create(CoachingRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Coaching>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Coaching>.Ok(store.Add(entity));
    }

    public ServiceResult<Coaching> Update(Guid uuid, CoachingRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Coaching>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Coaching>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Coaching>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
